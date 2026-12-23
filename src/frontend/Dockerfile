FROM node:24-alpine as build
WORKDIR /app


COPY package.json package-lock.json ./
RUN npm ci
COPY . .

ARG VITE_ENABLE_DEV_IDENTITY=false
ARG VITE_DEV_CUSTOMER_ID

ENV VITE_ENABLE_DEV_IDENTITY=${VITE_ENABLE_DEV_IDENTITY}
ENV VITE_DEV_CUSTOMER_ID=${VITE_DEV_CUSTOMER_ID}


RUN npm run build

FROM nginxinc/nginx-unprivileged:stable-alpine AS final
COPY --from=build /app/dist /usr/share/nginx/html
COPY nginx.conf /etc/nginx/conf.d/default.conf

EXPOSE 8080