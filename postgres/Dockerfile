# Base image for the build stage
FROM alpine:latest AS builder
WORKDIR /app
COPY postgres-init ./
RUN apk add --no-cache openssl

# Base image for the final PostgreSQL image
FROM postgres:18.1

# Copy initialization scripts from the builder stage
COPY --from=builder /app /docker-entrypoint-initdb.d

# Set the PostgreSQL environment variables (replace with your actual values)
ENV POSTGRES_USER=postgres
ENV POSTGRES_PASSWORD=amechato
ENV POSTGRES_DB=eCommerceUsersServiceDb

# Expose the PostgreSQL port
EXPOSE 5432