# Ingress and External Access

## Concepts
- ClusterIP Services provide internal access within the cluster
- NodePort and LoadBalancer expose Services through different mechanisms.
- An Ingress is an HTTP/HTTPS routing resource that manages external access to Services.
- The Ingress Controller implements routing rules and may provide TLS termination.
- In production, external DNS, certificates and firewall policies must be considered.

## Steps
- Verified that the Users, Products and Orders Services are reachable within the cluster.
- Inspected available IngressClasses
```powershell
kubectl get ingressclass    
No resources found
```

> **Kubernetes recommendation**: The Ingress API is stable but frozen. Kubernetes recommends Gateway API for new deployments. Ingress is still supported, but no further API development is planned.

> **Lab decision:** 
- We are using Kubernetes Gateway API instead of Ingress.
- We are using Envoy Gateway as the Gateway API controller.
- External traffic will be routed directly to the Users, Products and Orders Services, not to an API Gateway.

- Installed Envoy Gateway in the local Kubernetes cluster
```
kubectl apply --server-side -f https://github.com/envoyproxy/gateway/releases/download/v1.10.1/install.yaml
kubectl get pods -n envoy-gateway-system
NAME                             READY   STATUS    RESTARTS   AGE
envoy-gateway-755d848798-x6hfv   1/1     Running   0          112s

kubectl get deployments -n envoy-gateway-system
NAME            READY   UP-TO-DATE   AVAILABLE   AGE
envoy-gateway   1/1     1            1           2m10s

kubectl get crd gateways.gateway.networking.k8s.io
NAME                                 CREATED AT
gateways.gateway.networking.k8s.io   2026-12-16T09:30:02Z

kubectl get crd httproutes.gateway.networking.k8s.io
NAME                                   CREATED AT
httproutes.gateway.networking.k8s.io   2026-12-16T09:30:02Z
```

- Created a GatewayClass to register Envoy Gateway as the controller for Kubernetes Gateways
```powershell
kubectl get gatewayclass
No resources found

kubectl apply -f manifests/gateway/gatewayclass.yaml
kubectl describe gatewayclass eg
...
Status:
  Conditions:
    Last Transition Time:  2026-12-16T09:36:58Z
    Message:               Valid GatewayClass
    Observed Generation:   1
    Reason:                Accepted
    Status:                True
    Type:                  Accepted
```

- Created a Gateway resource to define the HTTP entry point to the Kubernetes cluster.

```powershell
kubectl apply -f manifests/gateway/gateway.yaml
kubectl get gateway -n ecommerce
NAME                CLASS   ADDRESS     PROGRAMMED   AGE
ecommerce-gateway   eg      localhost   True         26s
kubectl describe gateway ecommerce-gateway -n ecommerce
```

- Created an HTTPRoute for the Products Service
```powershell
kubectl apply -f manifests/gateway/products-route.yaml
kubectl get httproute products-route -n ecommerce
NAME             HOSTNAMES   AGE
products-route               22s
kubectl describe httproute products-route -n ecommerce
```
- Sent GET request from the host to http://localhost/api/products and verified the backend response
``` powershell
kubectl get services -n envoy-gateway-system
NAME                                         TYPE           CLUSTER-IP       EXTERNAL-IP   PORT(S)                                            AGE
envoy-ecommerce-ecommerce-gateway-45eb0ad9   LoadBalancer   10.102.248.40    localhost     80:31108/TCP                                       14m
envoy-gateway                                ClusterIP      10.103.208.137   <none>        18000/TCP,18001/TCP,18002/TCP,19001/TCP,9443/TCP   25m
# The default HTTP port (80) is already in use on the host machine by Apache (updating to 8088)
kubectl apply -f manifests/gateway/gateway.yaml

Invoke-RestMethod -Uri "http://localhost:8088/api/products" -Method Get
productId       : 10d7b110-ecdb-4921-85a4-58a5d1b32bf4
productName     : PlayStation 5
category        : Electronics
unitPrice       : 499,99
quantityInStock : 40
# remaining results ommited
```

- Configured a self-signed TLS certificate
```powershell
openssl version
OpenSSL 3.5.0 8 Apr 2025 (Library: OpenSSL 3.5.0 8 Apr 2025)
openssl req -x509 -nodes -days 365 -newkey rsa:2048 `
  -keyout manifests/tls/localhost.key `
  -out manifests/tls/localhost.crt `
  -subj "/CN=localhost" `
  -addext "subjectAltName=DNS:localhost"

kubectl create secret tls localhost-tls `
  --cert=manifests/tls/localhost.crt `
  --key=manifests/tls/localhost.key `
  -n ecommerce

kubectl get secret localhost-tls -n ecommerce
NAME            TYPE                DATA   AGE
localhost-tls   kubernetes.io/tls   2      36s
kubectl describe secret localhost-tls -n ecommerce
```

- Configure an HTTPS listener in the Gateway using the TLS Secret and port 443
```powershell
kubectl apply -f manifests/gateway/gateway.yaml
kubectl describe gateway ecommerce-gateway -n ecommerce
kubectl get services -n envoy-gateway-system
NAME                                         TYPE           CLUSTER-IP       EXTERNAL-IP   PORT(S)                                            AGE
envoy-ecommerce-ecommerce-gateway-45eb0ad9   LoadBalancer   10.102.248.40    localhost     8088:31962/TCP,443:30284/TCP                       52m
envoy-gateway                                ClusterIP      10.103.208.137   <none>        18000/TCP,18001/TCP,18002/TCP,19001/TCP,9443/TCP   64m

Invoke-RestMethod -Uri "https://localhost/api/products" -Method Get -SkipCertificateCheck
productId       : 10d7b110-ecdb-4921-85a4-58a5d1b32bf4
productName     : PlayStation 5
category        : Electronics
unitPrice       : 499,99
quantityInStock : 40
... 
```