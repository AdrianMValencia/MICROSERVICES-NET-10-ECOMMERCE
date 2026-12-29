# Base image for the build stage
FROM alpine:latest AS builder
WORKDIR /app
COPY mysql-init ./
RUN apk add --no-cache openssl

# Base image for the final MySQL image
FROM mysql:9.5.0

# Copy initialization scripts from the builder stage
COPY --from=builder /app /docker-entrypoint-initdb.d

# Set the MySQL environment variables (replace with your actual values)
ENV MYSQL_ROOT_PASSWORD=admin123

# Expose the MySQL port
EXPOSE 3306