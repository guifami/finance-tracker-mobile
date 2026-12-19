# syntax=docker/dockerfile:1

# The app in the browser, for who does not have a phone at hand.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /repo
COPY global.json Directory.Build.props Directory.Packages.props .editorconfig ./
COPY src src
RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet publish src/FinanceTracker.App --framework net10.0 --configuration Release --output /out

# The package for Android phones. "docker compose run --rm apk" copies it to the folder "out".
FROM --platform=linux/amd64 mcr.microsoft.com/dotnet/sdk:10.0 AS dotnet
FROM --platform=linux/amd64 cimg/android:2026.12 AS android
USER root
COPY --from=dotnet /usr/share/dotnet /usr/share/dotnet
ENV PATH=/usr/share/dotnet:$PATH DOTNET_CLI_TELEMETRY_OPTOUT=1
RUN dotnet workload install maui-android
WORKDIR /repo
COPY global.json Directory.Build.props Directory.Packages.props .editorconfig ./
COPY src src
RUN --mount=type=cache,target=/root/.nuget/packages \
    dotnet publish src/FinanceTracker.App -p:Phone=true -p:AndroidSdkDirectory=$ANDROID_HOME \
        --framework net10.0-android --configuration Release --output /out \
        # Emulated processors, as in a Mac with Apple chips, fail or stop in these two steps.
        -p:RunAOTCompilation=false -maxcpucount:1 -nodeReuse:false

FROM alpine:3.23 AS apk
COPY --from=android /out/*-Signed.apk /finance-tracker.apk
CMD ["cp", "/finance-tracker.apk", "/out/"]

FROM mcr.microsoft.com/dotnet/runtime:10.0 AS desktop
RUN apt-get update \
    && apt-get install -y --no-install-recommends \
        curl libfontconfig1 libgl1 libgtk-3-0t64 libx11-6 libxcursor1 libxext6 libxi6 libxrandr2 \
        novnc openbox procps tigervnc-standalone-server websockify \
    && rm -rf /var/lib/apt/lists/* \
    && useradd --create-home --uid 10001 person
COPY docker/rc.xml /etc/xdg/openbox/rc.xml
COPY docker/index.html /usr/share/novnc/index.html
COPY docker/start.sh /usr/local/bin/start
WORKDIR /app
COPY --from=build /out .
RUN mkdir /data && chown person /data
USER person
ENV XDG_DATA_HOME=/data
VOLUME /data
EXPOSE 6080
HEALTHCHECK --interval=5s --timeout=3s --start-period=40s --retries=12 \
    CMD ["sh", "-c", "curl -fsS http://localhost:6080/ && pgrep -x Xvnc && pgrep dotnet"]
ENTRYPOINT ["start"]
