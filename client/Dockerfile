# Build stage: Node builds the static files.
FROM node:26-alpine AS build
WORKDIR /src
# Packages are installed first, so they stay cached while only the code changes.
COPY package.json package-lock.json ./
RUN npm ci
COPY . .
RUN npm run build

# Runtime stage: nginx (running as an unprivileged user) serves the files and forwards /api.
FROM nginxinc/nginx-unprivileged:stable-alpine
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /src/dist /usr/share/nginx/html
