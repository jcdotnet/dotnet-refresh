Docker command to create the PostgreSQL container
```
docker run -d --name postgres-lab `
  -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=database_connection_lab `
  -p 5434:5432 `
  -v postgres-lab-data:/var/lib/postgresql/data `
  postgres:19
```