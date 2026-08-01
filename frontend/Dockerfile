# syntax=docker/dockerfile:1

FROM node:20-alpine
WORKDIR /app

COPY package.json package-lock.json .npmrc ./
RUN npm ci

COPY . .

EXPOSE 5173

# --host es obligatorio: por defecto Vite solo escucha en localhost dentro del contenedor,
# lo que impide que el mapeo de puertos de Docker (host -> contenedor) llegue al proceso.
CMD ["npm", "run", "dev", "--", "--host", "0.0.0.0"]
