# Health and Resource Management

## Concepts
- **Readiness probe:** determines whether a container should receive Service traffic
- **Liveness probe:** detects a container that should be restarted
- **Startup probe:** gives slow-starting applications time before liveness/readiness checks take effect.

## Steps
- Inspect Pod status
```powershell
kubectl get pods -n ecommerce
NAME                        READY   STATUS    RESTARTS       AGE
mongodb-686cf4594c-ld9p5    1/1     Running   1 (5h5m ago)   21h
mysql-cbf7cc7d-fkrdx        1/1     Running   1 (5h5m ago)   22h
orders-6b868c76dd-4sfnp     1/1     Running   0              3h37m
postgres-7b695d7bdd-vwr2c   1/1     Running   0              149m
products-68c55cb7f8-c4p8j   1/1     Running   1 (5h5m ago)   22h
rabbitmq-7db45bc5cf-gz8pn   1/1     Running   1 (5h5m ago)   23h
redis-79fcc46b5f-t7vw8      1/1     Running   1 (5h5m ago)   21h
users-8665bf67b4-7wl5q      1/1     Running   0              4h4m
users-8665bf67b4-whxv8      1/1     Running   0              4h4m

kubectl top pods -n ecommerce
```powershell
error: Metrics API not available
- Checked current CPU and memory 
```
kubectl top pods -n ecommerce
error: Metrics API not available
kubectl apply -f https://github.com/kubernetes-sigs/metrics-server/releases/latest/download/components.yaml
kubectl patch deployment metrics-server -n kube-system --type=json -p='[{"op":"add","path":"/spec/template/spec/containers/0/args/-","value":"--kubelet-insecure-tls"}]'

kubectl get pods -n kube-system
...
metrics-server-767bf95dcc-hm7b5          1/1     Running   0               45s
...
kubectl top pods -n ecommerce
NAME                        CPU(cores)   MEMORY(bytes)   
mongodb-686cf4594c-ld9p5    11m          436Mi           
mysql-cbf7cc7d-fkrdx        7m           502Mi           
orders-6b868c76dd-4sfnp     1m           48Mi            
postgres-7b695d7bdd-vwr2c   1m           28Mi            
products-68c55cb7f8-c4p8j   1m           41Mi            
rabbitmq-7db45bc5cf-gz8pn   5m           154Mi           
redis-79fcc46b5f-t7vw8      4m           14Mi            
users-8665bf67b4-7wl5q      1m           26Mi            
users-8665bf67b4-whxv8      1m           26Mi   
```

- Configured TCP readiness and liveness probes on the Users, Products and Orders API containers (port 8080)
```powershell
kubectl apply -f manifests/users/users-deployment.yaml
kubectl apply -f manifests/products/products-deployment.yaml
kubectl apply -f manifests/orders/orders-deployment.yaml
kubectl describe deployments users products orders -n ecommerce
```

- Configured a TCP startup probe on the PostgreSQL container (port 5432)
```powershell
kubectl apply -f manifests/users/postgres-deployment.yaml
```

- Added CPU and memory requests/limit to the containers
```powershell
kubectl top pods -n ecommerce
NAME                        CPU(cores)   MEMORY(bytes)   
mongodb-686cf4594c-ld9p5    10m          436Mi           
mysql-cbf7cc7d-fkrdx        6m           502Mi           
orders-75fd78846d-hcgfl     1m           44Mi            
postgres-674cdf5d64-7bd57   2m           27Mi            
products-c8f68f79f-lj9gw    1m           32Mi            
rabbitmq-7db45bc5cf-gz8pn   5m           154Mi           
redis-79fcc46b5f-t7vw8      4m           14Mi            
users-69ccc95448-n26r2      1m           27Mi            
users-69ccc95448-zpvvt      1m           31Mi        

kubectl apply -f manifests/users/users-deployment.yaml
kubectl apply -f manifests/products/products-deployment.yaml
kubectl apply -f manifests/orders/orders-deployment.yaml
kubectl describe pods -n ecommerce -l app.kubernetes.io/name=users
kubectl describe pods -n ecommerce -l app.kubernetes.io/name=products
kubectl describe pods -n ecommerce -l app.kubernetes.io/name=orders
```

- Temporarily configured an invalid readiness probe port (9999) to simulate a failed readiness check
``` powershell
kubectl apply -f manifests/products/products-deployment.yaml
kubectl get pods -n ecommerce -l app.kubernetes.io/name=products
NAME                        READY   STATUS    RESTARTS   AGE
products-686d796646-ld8bj   0/1     Running   0          20s
products-85d8f9f7d6-smjjv   1/1     Running   0          4m38s
# The new Pod is `Running` but `0/1 Ready` because the readiness probe failed
# The previous Pod remained available during the rolling update because the new Pod was not Ready
```

- Temporarily configured an invalid liveness probe port (9999) to observe container restarts
```powershell
kubectl apply -f manifests/products/products-deployment.yaml
kubectl get pods -n ecommerce -l app.kubernetes.io/name=products
NAME                        READY   STATUS    RESTARTS      AGE
products-6bf5b878f4-9kbtr   1/1     Running   1 (22s ago)   82s
```