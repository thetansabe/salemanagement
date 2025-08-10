# Stage 1: Build the Angular app
FROM node:16-alpine as builder

WORKDIR /app

COPY FrontEnd/admin/. ./

WORKDIR /app
RUN npm install
COPY . .
RUN npm run build

# Stage 2: Serve the built app using Nginx
FROM nginx:alpine

COPY --from=builder /app/dist/sale-management-ui /usr/share/nginx/html
COPY FrontEnd/admin/nginx.conf /etc/nginx/nginx.conf

CMD ["nginx", "-g", "daemon off;"]
EXPOSE 7001
