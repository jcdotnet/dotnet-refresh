# Updates and Rollbacks

## Concepts
- A Deployment rollout creates a new ReplicaSet and gradually replaces old Pods.
- `maxSurge` and `maxUnavailable` control the balance between extra capacity and unavailable replicas during a rolling update.
- Rollout history and rollback restore a previous Pod template revision
- A rollout can be stuck when new Pods cannot start or become Ready.

## Steps
- Checked the current image and rollout revision
``` powershell
kubectl get deployment products -n ecommerce -o wide
NAME       READY   UP-TO-DATE   AVAILABLE   AGE   CONTAINERS     IMAGES                              SELECTOR
products   1/1     1            1           43h   products-api   jcdotnet/ecommerce-products:1.0.0   app.kubernetes.io/name=products

kubectl rollout history deployment/products -n ecommerce
REVISION  CHANGE-CAUSE
1         <none>
2         <none>
3         <none>
4         <none>
8         <none>
10        <none>
11        <none>
```

- Configured the rolling update strategy in the Products Deployment using `maxSurge` and `maxUnavailable`
```
kubectl apply -f manifests/products/products-deployment.yaml
```

- Pushed a new image tag to simulate an application update.
```powershell
docker pull jcdotnet/ecommerce-products:1.0.0
docker tag jcdotnet/ecommerce-products:1.0.0 jcdotnet/ecommerce-products:1.0.1
docker push jcdotnet/ecommerce-products:1.0.1
```

- Updated the Products Deployment image to 1.0.1
```powershell
kubectl apply -f manifests/products/products-deployment.yaml
kubectl rollout status deployment/products -n ecommerce
Waiting for deployment "products" rollout to finish: 1 old replicas are pending termination...
Waiting for deployment "products" rollout to finish: 1 old replicas are pending termination...
deployment "products" successfully rolled out

kubectl get pods -n ecommerce
NAME                        READY   STATUS    RESTARTS      AGE
mongodb-686cf4594c-ld9p5    1/1     Running   2 (90m ago)   41h
mysql-cbf7cc7d-fkrdx        1/1     Running   2 (90m ago)   41h
orders-6c97669df5-wxvrx     1/1     Running   2 (89m ago)   18h
postgres-674cdf5d64-7bd57   1/1     Running   2 (90m ago)   18h
products-75dff6887c-26c72   1/1     Running   0             42s
rabbitmq-7db45bc5cf-gz8pn   1/1     Running   2 (90m ago)   42h
redis-79fcc46b5f-t7vw8      1/1     Running   2 (90m ago)   41h
users-7b95fbd98c-85z2k      1/1     Running   1 (90m ago)   18h
users-7b95fbd98c-r7jx9      1/1     Running   1 (90m ago)   18h

kubectl rollout history deployment/products -n ecommerce
REVISION  CHANGE-CAUSE
1         <none>
2         <none>
3         <none>
4         <none>
8         <none>
10        <none>
11        <none>
12        <none>

kubectl get replicasets -n ecommerce | Select-String "products"
NAME                  DESIRED   CURRENT   READY   AGE
products-5896d5bf4c   0         0         0       43h
products-686d796646   0         0         0       18h
products-68c55cb7f8   0         0         0       42h
products-6bf5b878f4   0         0         0       18h
products-75dff6887c   1         1         1       6m53s
products-84cbb9fd76   0         0         0       44h
products-85d8f9f7d6   0         0         0       18h
products-c8f68f79f    0         0         0       19h
```

- Deployed a non-existent image version (eg.: 9.9.9) to simulate a failed application update
```powershell
# kubectl apply triggers a rollout when the Pod template changes
kubectl apply -f manifests/products/products-deployment.yaml 
kubectl rollout status deployment/products -n ecommerce --timeout=30s
Waiting for deployment "products" rollout to finish: 1 old replicas are pending termination...
error: timed out waiting for the condition

kubectl get pods -n ecommerce -l app.kubernetes.io/name=products
NAME                        READY   STATUS             RESTARTS   AGE
products-55bf8f5f8b-s7fbp   0/1     ImagePullBackOff   0          85s
products-75dff6887c-26c72   1/1     Running            0          14m
```

- Rolled back the Products Deployment to the previous revision after the failed image update
```powershell
kubectl rollout undo deployment/products -n ecommerce
deployment.apps/products rolled back

kubectl rollout status deployment/products -n ecommerce
deployment "products" successfully rolled out

kubectl get deployment products -n ecommerce -o wide
NAME       READY   UP-TO-DATE   AVAILABLE   AGE   CONTAINERS     IMAGES                              SELECTOR
products   1/1     1            1           44h   products-api   jcdotnet/ecommerce-products:1.0.1   app.kubernetes.io/name=products

kubectl get pods -n ecommerce -l app.kubernetes.io/name=products
NAME                        READY   STATUS    RESTARTS   AGE
products-75dff6887c-26c72   1/1     Running   0          16m

kubectl rollout history deployment/products -n ecommerce
REVISION  CHANGE-CAUSE
1         <none>
2         <none>
3         <none>
4         <none>
8         <none>
10        <none>
11        <none>
13        <none>
14        <none>
```

- Restored the original Deployment configuration
```powershell
kubectl apply -f manifests/products/products-deployment.yaml
kubectl rollout status deployment/products -n ecommerce
kubectl get deployment products -n ecommerce -o wide
kubectl get pods -n ecommerce -l app.kubernetes.io/name=products
```