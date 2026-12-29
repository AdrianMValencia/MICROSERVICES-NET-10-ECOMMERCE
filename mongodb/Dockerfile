# Base image for the build stage
FROM alpine:latest AS builder
WORKDIR /app
COPY mongodb-init ./
RUN apk add --no-cache openssl

# Base image for the final MongoDB image
FROM mongo:latest

# Copy initialization scripts from the builder stage
COPY --from=builder /app /docker-entrypoint-initdb.d

# Set the MongoDB environment variables (replace with your actual values)
ENV MONGO_INITDB_DATABASE=eCommerceOrdersServiceDb

# Expose the MongoDB port
EXPOSE 27017