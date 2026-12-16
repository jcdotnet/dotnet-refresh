# Observability and Troubleshooting

## Concepts
- **Status** shows the current observed state of resources.
- **Events** explain scheduling, image, mount, probe and controller decisions (they are time-limited).
- **Container logs** show application output (`--previous` retrieves the previous container instance when available).
- **Metrics** show resource consumption, not the full health or correctness of an application.
- `kubectl describe`, selectors, EndpointSlices and controller status help trace relationships.

## Steps

- Checked the Current Status
```powershell
kubectl get deployments -n ecommerce
NAME       READY   UP-TO-DATE   AVAILABLE   AGE
mongodb    1/1     1            1           43h
mysql      1/1     1            1           44h
orders     1/1     1            1           46h
postgres   1/1     1            1           24h
products   1/1     1            1           44m
rabbitmq   1/1     1            1           44h
redis      1/1     1            1           43h
users      2/2     2            2           46h

kubectl get pods -n ecommerce -o wide
NAME                        READY   STATUS    RESTARTS        AGE   IP          NODE             NOMINATED NODE   READINESS GATES
mongodb-686cf4594c-ld9p5    1/1     Running   2 (3h30m ago)   43h   10.1.0.83   docker-desktop   <none>           <none>
mysql-cbf7cc7d-fkrdx        1/1     Running   2 (3h30m ago)   43h   10.1.0.80   docker-desktop   <none>           <none>
orders-6c97669df5-wxvrx     1/1     Running   2 (3h29m ago)   20h   10.1.0.78   docker-desktop   <none>           <none>
postgres-674cdf5d64-7bd57   1/1     Running   2 (3h30m ago)   20h   10.1.0.81   docker-desktop   <none>           <none>
products-85d8f9f7d6-4bgx7   1/1     Running   0               46m   10.1.0.93   docker-desktop   <none>           <none>
rabbitmq-7db45bc5cf-gz8pn   1/1     Running   2 (3h30m ago)   44h   10.1.0.75   docker-desktop   <none>           <none>
redis-79fcc46b5f-t7vw8      1/1     Running   2 (3h30m ago)   43h   10.1.0.72   docker-desktop   <none>           <none>
users-7b95fbd98c-85z2k      1/1     Running   1 (3h30m ago)   20h   10.1.0.76   docker-desktop   <none>           <none>
users-7b95fbd98c-r7jx9      1/1     Running   1 (3h30m ago)   20h   10.1.0.82   docker-desktop   <none>           <none>

kubectl get services -n ecommerce
NAME                    TYPE        CLUSTER-IP       EXTERNAL-IP   PORT(S)              AGE
mongodb                 ClusterIP   10.109.188.1     <none>        27017/TCP            43h
mysql                   ClusterIP   10.99.118.213    <none>        3306/TCP             44h
orders-microservice     ClusterIP   10.109.190.220   <none>        8080/TCP             45h
postgres                ClusterIP   10.104.43.234    <none>        5432/TCP             25h
products-microservice   ClusterIP   10.102.5.232     <none>        8080/TCP             46m
rabbitmq                ClusterIP   10.100.177.167   <none>        5672/TCP,15672/TCP   44h
redis                   ClusterIP   10.106.222.235   <none>        6379/TCP             43h
users-microservice      ClusterIP   10.99.81.159     <none>        8080/TCP             45h

kubectl get endpointslices -n ecommerce
NAME                          ADDRESSTYPE   PORTS        ENDPOINTS             AGE
mongodb-qnqzj                 IPv4          27017        10.1.0.83             43h
mysql-85mk6                   IPv4          3306         10.1.0.80             44h
orders-microservice-dfq8r     IPv4          8080         10.1.0.78             45h
postgres-qpzrm                IPv4          5432         10.1.0.81             25h
products-microservice-5rsw7   IPv4          8080         10.1.0.93             48m
rabbitmq-gnnx5                IPv4          15672,5672   10.1.0.75             44h
redis-wffdj                   IPv4          6379         10.1.0.72             43h
users-microservice-gphbf      IPv4          8080         10.1.0.76,10.1.0.82   45h

kubectl top pods -n ecommerce
NAME                        CPU(cores)   MEMORY(bytes)   
mongodb-686cf4594c-ld9p5    18m          437Mi           
mysql-cbf7cc7d-fkrdx        10m          514Mi           
orders-6c97669df5-wxvrx     2m           51Mi            
postgres-674cdf5d64-7bd57   1m           58Mi            
products-85d8f9f7d6-4bgx7   1m           61Mi            
rabbitmq-7db45bc5cf-gz8pn   8m           156Mi           
redis-79fcc46b5f-t7vw8      6m           15Mi            
users-7b95fbd98c-85z2k      1m           50Mi            
users-7b95fbd98c-r7jx9      1m           49Mi       

kubectl top nodes
NAME             CPU(cores)   CPU(%)   MEMORY(bytes)   MEMORY(%)   
docker-desktop   2115m        17%      3234Mi          42%   
```

- Inspected a Deployment and Pod
```powershell
kubectl describe deployment products -n ecommerce
# Checked replica status, container image, resource requests and limits, health probes, configuration references, conditions and events.
kubectl describe pod products-85d8f9f7d6-4bgx7 -n ecommerce
# Checked pod status, node assignment, container state, restart count, resource configuration, health probes and events.
```

- Inspected container logs
```powershell
kubectl logs products-85d8f9f7d6-4bgx7 -n ecommerce # current container
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://[::]:8080
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to shut down.
info: Microsoft.Hosting.Lifetime[0]
      Hosting environment: Production
info: Microsoft.Hosting.Lifetime[0]
      Content root path: /app

kubectl logs products-85d8f9f7d6-4bgx7 -n ecommerce --previous # previous container (if available)

```
- Listed namespace events sorted by time and identify warning events
```powershell
kubectl get events -n ecommerce --sort-by=.lastTimestamp
kubectl get events -n ecommerce --field-selector type=Warning --sort-by=.lastTimestamp
LAST SEEN   TYPE      REASON           OBJECT                             MESSAGE
6h50m       Warning   FailedGetScale   horizontalpodautoscaler/products   deployments.apps "products" not found
4h19m       Warning   FailedGetScale   horizontalpodautoscaler/products   Unauthorized
8m52s       Warning   Unhealthy        pod/orders-6c97669df5-wxvrx        Readiness probe failed: dial tcp 10.1.0.98:8080: connect: connection refused
8m46s       Warning   BackOff          pod/orders-6c97669df5-wxvrx        Back-off restarting failed container orders-api in pod orders-6c97669df5-wxvrx_ecommerce(bed931a1-e407-40fe-8ff4-27e6995e6a2e)
```

- Traced the external request path through Envoy Gateway, the backend Service and the application Pod.
- Request path: 
- Client -> Envoy Gateway (API Gateway/HttpRoute)-> products-microservice (ClusterIP service) -> Products pod (Web API 8080)

``` powershell
kubectl get gateway,httproute -n ecommerce
NAME                                                  CLASS   ADDRESS     PROGRAMMED   AGE
gateway.gateway.networking.k8s.io/ecommerce-gateway   eg      localhost   True         9h

NAME                                                 HOSTNAMES   AGE
httproute.gateway.networking.k8s.io/products-route               9h

kubectl get services -n envoy-gateway-system
NAME                                         TYPE           CLUSTER-IP       EXTERNAL-IP   PORT(S)                                            AGE
envoy-ecommerce-ecommerce-gateway-45eb0ad9   LoadBalancer   10.102.248.40    localhost     8088:31962/TCP,443:30284/TCP                       9h
envoy-gateway                                ClusterIP      10.103.208.137   <none>        18000/TCP,18001/TCP,18002/TCP,19001/TCP,9443/TCP   9h

kubectl get pods -n envoy-gateway-system
NAME                                                          READY   STATUS    RESTARTS      AGE
envoy-ecommerce-ecommerce-gateway-45eb0ad9-654df8c64c-zrmkp   2/2     Running   2 (17m ago)   9h
envoy-gateway-755d848798-x6hfv                                1/1     Running   1 (17m ago)   9h

kubectl get service products-microservice -n ecommerce
NAME                    TYPE        CLUSTER-IP     EXTERNAL-IP   PORT(S)    AGE
products-microservice   ClusterIP   10.102.5.232   <none>        8080/TCP   6h57m

kubectl get endpointslices -n ecommerce -l kubernetes.io/service-name=products-microservice
NAME                          ADDRESSTYPE   PORTS   ENDPOINTS    AGE
products-microservice-5rsw7   IPv4          8080    10.1.0.107   6h58m
```