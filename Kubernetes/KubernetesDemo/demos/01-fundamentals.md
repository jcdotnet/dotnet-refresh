# Kubernetes Fundamentals

## Prerequisites
kubectl and Docker desktop

## Concepts:
- **Cluster:** a Kubernetes environment made of a control plane and worker nodes.
- **Control plane:** exposes the Kubernetes API and makes scheduling/reconciliation decisions.
- **Node:** machine that runs Pods through a container runtime.
- **Pod:** smallest schedulable Kubernetes unit.
- **kubectl:** client for querying and changing the Kubernetes API.
- **Namespace:** logical scope for names and access boundaries.

## Completed steps:
- Checked existing Kubernetes contexts:

```powershell
kubectl config get-contexts
CURRENT   NAME                    CLUSTER                 ... 
*         ecommerce-aks-cluster   ecommerce-aks-cluster   ... 
# Previously deployed to Azure Kubernetes Service using the same eCommerce app  
kubectl config current-context
ecommerce-aks-cluster
```

- Enabled Kubernetes in Docker Desktop yo create a local cluster
```powershell
kubectl config get-contexts
CURRENT   NAME                    CLUSTER                 ...
          docker-desktop          docker-desktop          ...
*         ecommerce-aks-cluster   ecommerce-aks-cluster   ...   
kubectl config use-context docker-desktop
Switched to context "docker-desktop".
```

- Verified cluster connectivity
```powershell
kubectl cluster-info
Kubernetes control plane is running at https://kubernetes.docker.internal:6443
CoreDNS is running at https://kubernetes.docker.internal:6443/api/v1/namespaces/kube-system/services/kube-dns:dns/proxy
```

- Inspected cluster nodes and their status:
```powershell
kubectl get nodes -o wide
NAME             STATUS   ROLES           AGE   VERSION   INTERNAL-IP    EXTERNAL-IP   OS-IMAGE         KERNEL-VERSION                     CONTAINER-RUNTIME
docker-desktop   Ready    control-plane   11m   v1.34.1   192.168.65.3   <none>        Docker Desktop   6.6.87.2-microsoft-standard-WSL2   docker://29.0.1
```
- Inspected namespaces:
```powershell
kubectl get namespaces
NAME              STATUS   AGE
default           Active   14m
kube-node-lease   Active   14m
kube-public       Active   14m
kube-system       Active   14m
```

- Inspected Kubernetes system pods:
```powershell
kubectl get pods -n kube-system 
etcd-docker-desktop                      1/1     Running   0          14m
kube-apiserver-docker-desktop            1/1     Running   0          14m
kube-controller-manager-docker-desktop   1/1     Running   0          14m
kube-proxy-g46tk                         1/1     Running   0          14m
kube-scheduler-docker-desktop            1/1     Running   0          14m
storage-provisioner                      1/1     Running   0          14m
vpnkit-controller                        1/1     Running   0          14m
```
- Created the namespace for this demo
```powershell
kubectl apply -f namespace.yaml
kubectl get namespace ecommerce
NAME        STATUS   AGE
ecommerce   Active   8s
```

- Created a test Pod 
``` powershell
kubectl apply -f test-pod.yaml
pod/nginx-test created
kubectl get all -n ecommerce
NAME             READY   STATUS    RESTARTS   AGE
pod/nginx-test   1/1     Running   0          5s
kubectl get pods -n ecommerce --show-labels
NAME         READY   STATUS    RESTARTS   AGE   LABELS
nginx-test   1/1     Running   0          22s   app.kubernetes.io/name=nginx-test
kubectl get pods -n ecommerce -l app.kubernetes.io/name=nginx-test
NAME         READY   STATUS    RESTARTS   AGE
nginx-test   1/1     Running   0          2m39s
kubectl describe pod nginx-test -n ecommerce
...
Events:
  Type    Reason     Age   From               Message
  ----    ------     ----  ----               -------
  Normal  Scheduled  74s   default-scheduler  Successfully assigned ecommerce/nginx-test to docker-desktop
  Normal  Pulled     73s   kubelet            Container image "nginx:alpine" already present on machine
  Normal  Created    73s   kubelet            Created container: nginx
  Normal  Started    73s   kubelet            Started container nginx
```

- Deleted the Pod
``` powershell
kubectl delete pod nginx-test -n ecommerce
kubectl get pods -n ecommerce
No resources found in ecommerce namespace.
```