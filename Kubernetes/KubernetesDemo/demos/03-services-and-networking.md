# Services and Networking

Pod IPs are ephemeral, so clients should not depend on them, A **Service** selects matching Pods and provides a stable virtual IP and DNS name.

**ClusterIP** is the default internal Service type.

## Steps

- Created `users-service.yaml` with a ClusterIP Service selecting the Users API Pods.
``` powershell
kubectl apply -f users-service.yaml
kubectl get services -n ecommerce
NAME                 TYPE        CLUSTER-IP     EXTERNAL-IP   PORT(S)    AGE
users-microservice   ClusterIP   10.99.81.159   <none>        8080/TCP   14s

kubectl describe service users-microservice -n ecommerce
IP:                       10.99.81.159
IPs:                      10.99.81.159
Port:                     <unset>  8080/TCP
TargetPort:               8080/TCP
Endpoints:                10.1.0.9:8080,10.1.0.10:8080
Session Affinity:         None
Internal Traffic Policy:  Cluster
Events:                   <none>

kubectl get endpointslices -n ecommerce
NAME                       ADDRESSTYPE   PORTS   ENDPOINTS            AGE
users-microservice-gphbf   IPv4          8080    10.1.0.9,10.1.0.10   3m27s

kubectl describe endpointslice -n ecommerce
Name:         users-microservice-gphbf
Namespace:    ecommerce
Labels:       endpointslice.kubernetes.io/managed-by=endpointslice-controller.k8s.io
              kubernetes.io/service-name=users-microservice
Annotations:  endpoints.kubernetes.io/last-change-trigger-time: 2026-12-14T15:28:56Z
AddressType:  IPv4
Ports:
  Name     Port  Protocol
  ----     ----  --------
  <unset>  8080  TCP
Endpoints:
  - Addresses:  10.1.0.9
    Conditions:
      Ready:    true
    Hostname:   <unset>
    TargetRef:  Pod/users-59759889db-qtccw
    NodeName:   docker-desktop
    Zone:       <unset>
  - Addresses:  10.1.0.10
    Conditions:
      Ready:    true
    Hostname:   <unset>
    TargetRef:  Pod/users-59759889db-56p42
    NodeName:   docker-desktop
    Zone:       <unset>
Events:         <none>
```

- Sent an HTTP request from inside the cluster to a known Users endpoint
```
kubectl get service users-microservice -n ecommerce
NAME                 TYPE        CLUSTER-IP     EXTERNAL-IP   PORT(S)    AGE
users-microservice   ClusterIP   10.99.81.159   <none>        8080/TCP   9m53s

# Forwarding local port 8080 to port 8080 of the Users Service
kubectl port-forward service/users-microservice 8080:8080 -n ecommerce
Forwarding from 127.0.0.1:8080 -> 8080
Forwarding from [::1]:8080 -> 8080
# Now, we can open the browser and call GET http://localhost:8080/api/users/99999999-9999-9999-9999-999999999999
# Response: 404 (user not found)
```

- Same with products and orders
```powershell
kubectl apply -f products-service.yaml
kubectl describe service products-microservice -n ecommerce
kubectl get endpointslices -n ecommerce
kubectl apply -f orders-service.yaml

kubectl get services -n ecommerce
NAME                    TYPE        CLUSTER-IP       EXTERNAL-IP   PORT(S)    AGE
orders-microservice     ClusterIP   10.109.190.220   <none>        8080/TCP   4s
products-microservice   ClusterIP   10.108.139.45    <none>        8080/TCP   57s
users-microservice      ClusterIP   10.99.81.159     <none>        8080/TCP   22m

kubectl describe service orders-microservice -n ecommerce
kubectl get endpointslices -n ecommerce

kubectl port-forward service/products-microservice 8081:8080 -n ecommerce
# Browser: http://localhost:8081/api/products
# Request failed because the RabbitMQ Service is not yet available.
```

- Added RabbitMQ service
```powershell
kubectl apply -f rabbitmq-deployment.yaml
kubectl apply -f rabbitmq-service.yaml  

kubectl get deployments -n ecommerce
NAME       READY   UP-TO-DATE   AVAILABLE   AGE
orders     1/1     1            1           90m
products   1/1     1            1           91m
rabbitmq   1/1     1            1           3m29s
users      2/2     2            2           111m
kubectl get services -n ecommerce
NAME                    TYPE        CLUSTER-IP       EXTERNAL-IP   PORT(S)              AGE
orders-microservice     ClusterIP   10.109.190.220   <none>        8080/TCP             29m
products-microservice   ClusterIP   10.108.139.45    <none>        8080/TCP             29m
rabbitmq                ClusterIP   10.100.177.167   <none>        5672/TCP,15672/TCP   9m21s
users-microservice      ClusterIP   10.99.81.159     <none>        8080/TCP             51m
kubectl get pods -n ecommerce
NAME                        READY   STATUS             RESTARTS      AGE
orders-6b447c97bf-6rtj2     0/1     CrashLoopBackOff   2 (18s ago)   45s
products-5896d5bf4c-vw4kb   1/1     Running            0             19m
rabbitmq-7db45bc5cf-gz8pn   1/1     Running            0             4m11s
users-59759889db-56p42      1/1     Running            0             97m
users-59759889db-qtccw      1/1     Running            0             98m

kubectl logs deployment/orders -n ecommerce
fail: Microsoft.Extensions.Hosting.Internal.Host[11]
      Hosting failed to start
      RabbitMQ.Client.Exceptions.OperationInterruptedException: The AMQP operation was interrupted: AMQP close-reason, initiated by Peer, code=403, text='ACCESS_REFUSED - operation not permitted on the default exchange', classId=40, methodId=10
         at RabbitMQ.Client.Impl.Channel.ExchangeDeclareAsync(String exchange, String type, Boolean durable, Boolean autoDelete, 
...
```

- Added RABBITMQ_PRODUCTS_EXCHANGE to Orders Deployment
``` powershell
kubectl apply -f orders-deployment.yaml
kubectl get deployments -n ecommerce
kubectl get pods -n ecommerce -w
NAME                        READY   STATUS    RESTARTS   AGE
orders-677bcf7f-4tc4j       1/1     Running   0          14s
products-5896d5bf4c-vw4kb   1/1     Running   0          26m
rabbitmq-7db45bc5cf-gz8pn   1/1     Running   0          11m
users-59759889db-56p42      1/1     Running   0          104m
users-59759889db-qtccw      1/1     Running   0          105m
```

- GET http://localhost:8081/api/products
```JSON
{
  "message": "Unable to connect to any of the specified MySQL hosts",
  "type": "MySql.Data.MySqlClient.MySqlException"
}
```

- Added MySQL database (moved yaml files to /manifest)
```powershell
kubectl apply -f manifests/products/database/mysql-init-configmap.yaml
kubectl apply -f manifests/products/mysql-deployment.yaml
kubectl apply -f manifests/products/mysql-service.yaml
kubectl apply -f manifests/products/products-deployment.yaml
kubectl get deployments -n ecommerce
kubectl get services -n ecommerce
kubectl get pods -n ecommerce
```

- GET http://localhost:8081/api/products
```JSON
[
  {
    "productId": "10d7b110-ecdb-4921-85a4-58a5d1b32bf4",
    "productName": "PlayStation 5",
    "category": "Electronics",
    "unitPrice": 499.99,
    "quantityInStock": 40
  },
  // remaining products ommited
]
```

- Finally, sent an HTTP request to a known Orders endpoint
``` powershell
kubectl port-forward service/orders-microservice 8082:8080 -n ecommerce
# Browser: http://localhost:8082/api/orders
# Request failed because Mongo is not yet available.
```

- Added Mongo and Redis for the Orders microservice
```powershell
kubectl apply -f manifests/orders/mongodb-init-configmap.yaml
kubectl apply -f manifests/orders/mongodb-deployment.yaml
kubectl apply -f manifests/orders/mongodb-service.yaml
kubectl apply -f manifests/orders/redis-deployment.yaml
kubectl apply -f manifests/orders/redis-service.yaml
kubectl apply -f manifests/orders/orders-deployment.yaml
kubectl get deployments,pods,services -n ecommerce
```

- GET http://localhost:8082/api/orders
```JSON
[
  {
    "orderId": "4d9b6010-48e6-4a0e-bd4e-461c85c32c1d",
    "userId": "c32f8b42-60e6-4c02-90a7-9143ab37189f",
    "orderDate": "2050-10-20T08:00:00Z",
    "totalAmount": 2799.98,
    "orderItems": [
      {
        "productId": "1a9df78b-3f46-4c3d-9f2a-1b9f69292a77",
        "unitPrice": 1299.99,
        "quantity": 1,
        "totalPrice": 1299.99,
        "productName": null,
        "category": null
      },
      {
        "productId": "2c8e8e7c-97a3-4b11-9a1b-4dbe681cfe17",
        "unitPrice": 1499.99,
        "quantity": 1,
        "totalPrice": 1499.99,
        "productName": null,
        "category": null
      }
    ],
    "userDisplayName": null,
    "email": null
  },
  // Remaining orders ommited
]
```

- Pending: Deployed PostgreSQL for the Users API
``` powershell
kubectl apply -f manifests/users/postgres-deployment.yaml
kubectl apply -f manifests/users/postgres-service.yaml
kubectl get deployments,pods -n ecommerce
kubectl get services -n ecommerce
NAME                    TYPE        CLUSTER-IP       EXTERNAL-IP   PORT(S)              AGE
mongodb                 ClusterIP   10.109.188.1     <none>        27017/TCP            17h
mysql                   ClusterIP   10.99.118.213    <none>        3306/TCP             18h
orders-microservice     ClusterIP   10.109.190.220   <none>        8080/TCP             19h
postgres                ClusterIP   10.108.37.186    <none>        5432/TCP             3m43s
products-microservice   ClusterIP   10.108.139.45    <none>        8080/TCP             19h
rabbitmq                ClusterIP   10.100.177.167   <none>        5672/TCP,15672/TCP   18h
redis                   ClusterIP   10.106.222.235   <none>        6379/TCP             17h
users-microservice      ClusterIP   10.99.81.159     <none>        8080/TCP             19h
```