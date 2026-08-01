# syntax=docker/dockerfile:1

FROM node:20-alpine
WORKDIR /app

COPY package.json package-lock.json ./
# --legacy-peer-deps: openapi-typescript declara peer typescript@^5.x, pero el proyecto usa ~6.0.2
# (más nuevo). Es un desfase cosmético del rango declarado por openapi-typescript, no un problema
# real de compatibilidad -- se usó el mismo flag al instalar localmente (ver DECISIONES.md).
RUN npm ci --legacy-peer-deps

COPY . .

EXPOSE 5173

# --host es obligatorio: por defecto Vite solo escucha en localhost dentro del contenedor,
# lo que impide que el mapeo de puertos de Docker (host -> contenedor) llegue al proceso.
CMD ["npm", "run", "dev", "--", "--host", "0.0.0.0"]
