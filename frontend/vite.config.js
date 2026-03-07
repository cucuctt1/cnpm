import { defineConfig, loadEnv } from "vite";
import react from "@vitejs/plugin-react";
var getHostFromUrl = function (value) {
    if (!value) {
        return "";
    }
    try {
        return new URL(value).hostname;
    }
    catch (_a) {
        return value.replace(/^https?:\/\//, "").split("/")[0] || "";
    }
};
export default defineConfig(function (_a) {
    var mode = _a.mode;
    var env = loadEnv(mode, ".", "");
    var feNgrokHost = env.VITE_FE_NGROK_HOST || getHostFromUrl(env.VITE_FE_NGROK_URL);
    var hmrHost = env.VITE_HMR_HOST || feNgrokHost;
    var enableTunnelHmr = env.VITE_ENABLE_TUNNEL_HMR === "true" || env.VITE_ENABLE_TUNNEL_HMR === "1";
    var apiProxyTarget = env.VITE_API_PROXY_TARGET || env.VITE_BE_NGROK_URL || "http://127.0.0.1:5155";
    var allowedHosts = (env.VITE_ALLOWED_HOSTS || "localhost,127.0.0.1,.ngrok-free.app,.ngrok.io")
        .split(",")
        .map(function (item) { return item.trim(); })
        .filter(Boolean);
    if (feNgrokHost && allowedHosts.indexOf(feNgrokHost) === -1) {
        allowedHosts.push(feNgrokHost);
    }
    return {
        plugins: [react()],
        server: {
            host: true,
            port: Number(env.VITE_DEV_PORT || 5173),
            strictPort: true,
            allowedHosts: allowedHosts,
            hmr: enableTunnelHmr && hmrHost
                ? {
                    host: hmrHost,
                    protocol: (env.VITE_HMR_PROTOCOL || "wss"),
                    clientPort: Number(env.VITE_HMR_CLIENT_PORT || 443)
                }
                : undefined,
            proxy: {
                "/api": {
                    target: apiProxyTarget,
                    changeOrigin: true,
                    secure: false,
                    headers: {
                        "ngrok-skip-browser-warning": "true",
                        "User-Agent": "vite-dev-proxy"
                    }
                }
            }
        }
    };
});
