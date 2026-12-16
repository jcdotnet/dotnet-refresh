# Pods and Deployments

## Completed steps

- Inspected [Users microservice API Dockerfile](https://github.com/jcdotnet/dotnet-lab/blob/dev/asp.net/core/eCommerceApp/eCommerce.UsersService/eCommerce.API/Dockerfile)
- Built image and gave it an explicit local tag (skipped: already had a Docker Hub repository)

- Created the Users microservice Deployment
```powershell
kubectl apply -f users-deployment.yaml
kubectl get pods -n ecommerce
NAME                     READY   STATUS    RESTARTS   AGE
users-59759889db-rrsrq   1/1     Running   0          22s

kubectl get deployment users -n ecommerce
NAME    READY   UP-TO-DATE   AVAILABLE   AGE
users   1/1     1            1           2m3s

kubectl get replicasets -n ecommerce
NAME               DESIRED   CURRENT   READY   AGE
users-59759889db   1         1         1       2m12s

kubectl get pods -n ecommerce
NAME                     READY   STATUS    RESTARTS   AGE
users-59759889db-rrsrq   1/1     Running   0          2m20s

kubectl describe deployment users -n ecommerce
Name:                   users
Namespace:              ecommerce
CreationTimestamp:      Mon, 14 Dec 2026 15:28:26 +0100
Labels:                 app.kubernetes.io/name=users
Annotations:            deployment.kubernetes.io/revision: 1
Selector:               app.kubernetes.io/name=users
Replicas:               1 desired | 1 updated | 1 total | 1 available | 0 unavailable
StrategyType:           RollingUpdate
MinReadySeconds:        0
RollingUpdateStrategy:  25% max unavailable, 25% max surge
Pod Template:
  Labels:  app.kubernetes.io/name=users
  Containers:
   users-api:
    Image:         jcdotnet/ecommerce-users:1.0.0
    Port:          8080/TCP
    Host Port:     0/TCP
    Environment:   <none>
    Mounts:        <none>
  Volumes:         <none>
  Node-Selectors:  <none>
  Tolerations:     <none>
Conditions:
  Type           Status  Reason
  ----           ------  ------
  Available      True    MinimumReplicasAvailable
  Progressing    True    NewReplicaSetAvailable
OldReplicaSets:  <none>
NewReplicaSet:   users-59759889db (1/1 replicas created)
Events:
  Type    Reason             Age    From                   Message
  ----    ------             ----   ----                   -------
  Normal  ScalingReplicaSet  2m28s  deployment-controller  Scaled up replica set users-59759889db from 0 to 1
kubectl describe replicaset users-59759889db -n ecommerce
Name:           users-59759889db
Namespace:      ecommerce
Selector:       app.kubernetes.io/name=users,pod-template-hash=59759889db
Labels:         app.kubernetes.io/name=users
                pod-template-hash=59759889db
Annotations:    deployment.kubernetes.io/desired-replicas: 1
                deployment.kubernetes.io/max-replicas: 2
                deployment.kubernetes.io/revision: 1
Controlled By:  Deployment/users
Replicas:       1 current / 1 desired
Pods Status:    1 Running / 0 Waiting / 0 Succeeded / 0 Failed
Pod Template:
  Labels:  app.kubernetes.io/name=users
           pod-template-hash=59759889db
  Containers:
   users-api:
    Image:         jcdotnet/ecommerce-users:1.0.0
    Port:          8080/TCP
    Host Port:     0/TCP
    Environment:   <none>
    Mounts:        <none>
  Volumes:         <none>
  Node-Selectors:  <none>
  Tolerations:     <none>
Events:
  Type    Reason            Age    From                   Message
  ----    ------            ----   ----                   -------
  Normal  SuccessfulCreate  6m57s  replicaset-controller  Created pod: users-59759889db-rrsrq

kubectl describe pod users-59759889db-rrsrq -n ecommerce 
Name:             users-59759889db-rrsrq
Namespace:        ecommerce
Priority:         0
Service Account:  default
Node:             docker-desktop/192.168.65.3
Start Time:       Mon, 14 Dec 2026 15:28:26 +0100
Labels:           app.kubernetes.io/name=users
                  pod-template-hash=59759889db
Annotations:      <none>
Status:           Running
IP:               10.1.0.8
IPs:
  IP:           10.1.0.8
Controlled By:  ReplicaSet/users-59759889db
Containers:
  users-api:
    Container ID:   docker://356763c8daf014d6d67cf8e3d5705801d8778d0ea7ab01b8ea881d6dbd26e74f
    Image:          jcdotnet/ecommerce-users:1.0.0
    Image ID:       docker-pullable://jcdotnet/ecommerce-users@sha256:8ac66d3827ff441a3906c05db9124bb324487049d1436d10defa380ead980de2
    Port:           8080/TCP
    Host Port:      0/TCP
    State:          Running
      Started:      Mon, 14 Dec 2026 15:28:27 +0100
    Ready:          True
    Restart Count:  0
    Environment:    <none>
    Mounts:
      /var/run/secrets/kubernetes.io/serviceaccount from kube-api-access-nhxbp (ro)
Conditions:
  Type                        Status
  PodReadyToStartContainers   True 
  Initialized                 True 
  Ready                       True 
  ContainersReady             True 
  PodScheduled                True 
Volumes:
  kube-api-access-nhxbp:
    Type:                    Projected (a volume that contains injected data from multiple sources)
    TokenExpirationSeconds:  3607
    ConfigMapName:           kube-root-ca.crt
    Optional:                false
    DownwardAPI:             true
QoS Class:                   BestEffort
Node-Selectors:              <none>
Tolerations:                 node.kubernetes.io/not-ready:NoExecute op=Exists for 300s
                             node.kubernetes.io/unreachable:NoExecute op=Exists for 300s
Events:
  Type    Reason     Age    From               Message
  ----    ------     ----   ----               -------
  Normal  Scheduled  7m56s  default-scheduler  Successfully assigned ecommerce/users-59759889db-rrsrq to docker-desktop
  Normal  Pulled     7m55s  kubelet            Container image "jcdotnet/ecommerce-users:1.0.0" already present on machine
  Normal  Created    7m55s  kubelet            Created container: users-api
  Normal  Started    7m55s  kubelet            Started container users-api

```
- Increased the Users Deployment replicas from 1 to 2
``` powershell
kubectl apply -f users-deployment.yaml
kubectl get pods -n ecommerce
NAME                     READY   STATUS    RESTARTS   AGE
users-59759889db-qtccw   1/1     Running   0          7s
users-59759889db-rrsrq   1/1     Running   0          14m
kubectl delete pod users-59759889db-rrsrq -n ecommerce
kubectl get pods -n ecommerce -w
NAME                     READY   STATUS    RESTARTS   AGE
users-59759889db-56p42   1/1     Running   0          6s
users-59759889db-qtccw   1/1     Running   0          28s
# The Deployment creates a replacement Pod when one is deleted
```

- Created the Products and Orders microservice Deployments (used images from Docker Hub as well)
```powershell
kubectl apply -f products-deployment.yaml
kubectl apply -f orders-deployment.yaml
kubectl get deployments -n ecommerce
NAME       READY   UP-TO-DATE   AVAILABLE   AGE
orders     0/1     1            0           56s
products   1/1     1            1           2m
users      2/2     2            2           22m
```

- Investigating the Pod startup failure
```
kubectl get pods -n ecommerce       
NAME                        READY   STATUS    RESTARTS      AGE
orders-75477dcbf-zrp4b      0/1     Error     4 (53s ago)   108s
products-84cbb9fd76-pwncc   1/1     Running   0             2m52s
users-59759889db-56p42      1/1     Running   0             8m19s
users-59759889db-qtccw      1/1     Running   0             8m41s

kubectl describe pod orders-75477dcbf-zrp4b -n ecommerce 
/var/run/secrets/kubernetes.io/serviceaccount from kube-api-access-qw7q5 (ro)
Conditions:
  Type                        Status
  PodReadyToStartContainers   True 
  Initialized                 True 
  Ready                       False 
  ContainersReady             False 
  PodScheduled                True 
Volumes:
  kube-api-access-qw7q5:
    Type:                    Projected (a volume that contains injected data from multiple sources)
    TokenExpirationSeconds:  3607
    ConfigMapName:           kube-root-ca.crt
    Optional:                false
    DownwardAPI:             true
QoS Class:                   BestEffort
Node-Selectors:              <none>
Tolerations:                 node.kubernetes.io/not-ready:NoExecute op=Exists for 300s
                             node.kubernetes.io/unreachable:NoExecute op=Exists for 300s
Events:
  Type     Reason     Age                  From               Message
  ----     ------     ----                 ----               -------
  Normal   Scheduled  2m48s                default-scheduler  Successfully assigned ecommerce/orders-75477dcbf-zrp4b to docker-desktop
  Normal   Pulled     70s (x5 over 2m47s)  kubelet            Container image "jcdotnet/ecommerce-orders:1.0.0" already present on machine
  Normal   Created    70s (x5 over 2m47s)  kubelet            Created container: orders-api
  Normal   Started    70s (x5 over 2m47s)  kubelet            Started container orders-api
  Warning  BackOff    1s (x12 over 2m41s)  kubelet            Back-off restarting failed container orders-api in pod orders-75477dcbf-zrp4b_ecommerce(064d76c8-1a69-4bec-a00f-bf7cc973f188)

kubectl logs orders-75477dcbf-zrp4b -n ecommerce
fail: Microsoft.Extensions.Hosting.Internal.Host[11]
      Hosting failed to start
      System.ArgumentNullException: Value cannot be null. (Parameter 'userName')
         at RabbitMQ.Client.BasicCredentialsProvider..ctor(String name, String userName, String password)
         at RabbitMQ.Client.ConnectionConfig..ctor(String virtualHost, String userName, String password, ICredentialsProvider 
...
```

- Added RabbitMQ credentials to the yaml file
```powershell
kubectl apply -f orders-deployment.yaml
kubectl get pods -n ecommerce
NAME                        READY   STATUS    RESTARTS   AGE
orders-5fffd849bc-4dwqb     1/1     Running   0          7s
products-84cbb9fd76-pwncc   1/1     Running   0          14m
users-59759889db-56p42      1/1     Running   0          20m
users-59759889db-qtccw      1/1     Running   0          20m
```