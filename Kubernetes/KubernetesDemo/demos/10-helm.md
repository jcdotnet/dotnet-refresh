# Helm (Kubernetes Package Manager)

## Concepts
- Helm is a package manager and templating/release tool for Kubernetes.
- A **Chart** contains templates, metadata and default values.
- `values.yaml` supplies defaults (additional values files and `--set` can override them).
- A Helm **release** is an installed instance of a chart.
- Helm does not replace understanding the underlying Kubernetes objects.

## Steps
- Installed Helm CLI
```powershell
winget install Helm.Helm
helm version
version.BuildInfo{Version:"v4.3.3", GitCommit:"cd79a8946f4c14b5c153fe988f14d0b2fe32f11c", GitTreeState:"clean", GoVersion:"go1.27.4", KubeClientVersion:"v1.37"}
```
- Created the initial Helm chart structure for the Products microservice.
```powershell
helm create helm/products
rm helm/products/templates/hpa.yaml
rm helm/products/templates/httproute.yaml
rm helm/products/templates/ingress.yaml
rm helm/products/templates/serviceaccount.yaml
rm helm/products/templates/NOTES.txt
rm -r helm/products/templates/tests
```
- Configured the Chart metadata and the default Chart values
- Updated the Products Deployment template (helm/products/templates/deployment.yaml)
- Updated the Products Service template (helm/products/templates/service.yaml)
- Simplified the Helm helper templates

- Validated the Helm chart templates
```powershell
helm template products helm/products -n ecommerce
---
# Source: products/templates/service.yaml
apiVersion: v1
kind: Service
metadata:
  name: products-microservice
  labels:
    app.kubernetes.io/name: products
spec:
  type: ClusterIP
  ports:
    - port: 8080
      targetPort: 8080
      protocol: TCP
      name: http
  selector:
    app.kubernetes.io/name: products

---
# Source: products/templates/deployment.yaml
apiVersion: apps/v1
kind: Deployment
metadata:
  name: products
  namespace: ecommerce
  labels:
    app.kubernetes.io/name: products
spec:
  replicas: 1
  selector:
    matchLabels:
      app.kubernetes.io/name: products
  strategy:
    type: RollingUpdate
    rollingUpdate:
      maxSurge: 1
      maxUnavailable: 0
  template:
    metadata:
      labels:
        app.kubernetes.io/name: products
    spec:
      containers:
        - name: products-api
          image: "jcdotnet/ecommerce-products:1.0.0"
          imagePullPolicy: IfNotPresent
          ports:
            - containerPort: 8080
          envFrom:
            - configMapRef:
                name: products-config
            - secretRef:
                name: products-secret
          readinessProbe:
            tcpSocket:
              port: 8080
            initialDelaySeconds: 10
            periodSeconds: 10
          livenessProbe:
            tcpSocket:
              port: 8080
            initialDelaySeconds: 15
            periodSeconds: 20
          resources:
            limits:
              cpu: 200m
              memory: 128Mi
            requests:
              cpu: 50m
              memory: 64Mi

helm lint helm/products
==> Linting helm/products
[INFO] Chart.yaml: icon is recommended

1 chart(s) linted, 0 chart(s) failed
```

- Installed the Products Helm chart in the ecommerce namespace as a Helm release.
```powershell
kubectl delete deployment products -n ecommerce # removing esisting Products Deployment
kubectl delete service products-microservice -n ecommerce # removing esisting Products Service
helm install products helm/products -n ecommerce
STATUS: deployed
REVISION: 1
DESCRIPTION: Install complete
TEST SUITE: None

helm list -n ecommerce
NAME            NAMESPACE       REVISION        UPDATED                                 STATUS          CHART           APP VERSION
products        ecommerce       1               2026-12-16 13:13:47.6587607 +0100 CET   deployed        products-0.1.0  1.0.0      

kubectl get deployments,pods,services -n ecommerce -l app.kubernetes.io/name=products
NAME                       READY   UP-TO-DATE   AVAILABLE   AGE
deployment.apps/products   1/1     1            1           43s

NAME                            READY   STATUS    RESTARTS   AGE
pod/products-85d8f9f7d6-4bgx7   1/1     Running   0          43s

NAME                            TYPE        CLUSTER-IP     EXTERNAL-IP   PORT(S)    AGE
service/products-microservice   ClusterIP   10.102.5.232   <none>        8080/TCP   43s
```

- Verified that the Products microservice remained accessible through its Kubernetes Service
```powershell
kubectl port-forward service/products-microservice 8080:8080 -n ecommerce
Invoke-RestMethod -Uri "http://localhost:8080/api/products" -Method Get
productId       : 10d7b110-ecdb-4921-85a4-58a5d1b32bf4
productName     : PlayStation 5
category        : Electronics
unitPrice       : 499,99
quantityInStock : 40
#rest of the products ommited
```

- Upgraded the Products Helm release (replicaCount: 2 in helm/products/values.yaml)
```powershell
helm upgrade products helm/products -n ecommerce
STATUS: deployed
REVISION: 2
DESCRIPTION: Upgrade complete
TEST SUITE: None

helm list -n ecommerce
NAME            NAMESPACE       REVISION        UPDATED                                 STATUS          CHART           APP VERSION
products        ecommerce       2               2026-12-16 13:20:36.606445 +0100 CET    deployed        products-0.1.0  1.0.0   

kubectl get deployment products -n ecommerce
NAME       READY   UP-TO-DATE   AVAILABLE   AGE
products   2/2     2            2           7m20s

kubectl get pods -n ecommerce -l app.kubernetes.io/name=products
NAME                        READY   STATUS    RESTARTS   AGE
products-85d8f9f7d6-4bgx7   1/1     Running   0          7m30s
products-85d8f9f7d6-wld9g   1/1     Running   0          41s

helm history products -n ecommerce
REVISION        UPDATED                         STATUS          CHART           APP VERSION     DESCRIPTION     
1               Wed Dec 16 13:13:47 2026        superseded      products-0.1.0  1.0.0           Install complete
2               Wed Dec 16 13:20:36 2026        deployed        products-0.1.0  1.0.0           Upgrade complete
```

- Rolled back the Helm release
```powershell
helm rollback products 1 -n ecommerce
Rollback was a success! Happy Helming!

kubectl rollout status deployment/products -n ecommerce
deployment "products" successfully rolled out

kubectl get deployment products -n ecommerce
NAME       READY   UP-TO-DATE   AVAILABLE   AGE
products   1/1     1            1           9m12s

kubectl get pods -n ecommerce -l app.kubernetes.io/name=products
NAME                        READY   STATUS    RESTARTS   AGE
products-85d8f9f7d6-4bgx7   1/1     Running   0          9m24s
```