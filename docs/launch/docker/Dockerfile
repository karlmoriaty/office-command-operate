FROM alpine:3.20

ARG VERSION=1.3.4
ARG TARGETARCH

RUN apk add --no-cache ca-certificates wget \
    && case "$TARGETARCH" in \
         amd64) ARCH=x64 ;; \
         arm64) ARCH=arm64 ;; \
         *) echo "unsupported arch: $TARGETARCH" >&2; exit 1 ;; \
       esac \
    && wget -qO /usr/local/bin/cmd_op \
         "https://github.com/karlmoriaty/office-command-operate/releases/download/v${VERSION}/cmd_op-linux-alpine-${ARCH}" \
    && chmod +x /usr/local/bin/cmd_op \
    && cmd_op --version

ENTRYPOINT ["cmd_op"]
CMD ["mcp"]
