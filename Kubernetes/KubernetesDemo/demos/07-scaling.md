# Scaling

## Steps

- Scaled the Products API Deployment from one to two replicas.
```powershell
kubectl scale deployment products --replicas=2 -n ecommerce
kubectl get pods -n ecommerce -l app.kubernetes.io/name=products
NAME                        READY   STATUS    RESTARTS   AGE
products-85d8f9f7d6-58665   1/1     Running   0          7m
products-85d8f9f7d6-nj5pg   1/1     Running   0          47s
```

kubectl get endpoints products-microservice -n ecommerce
Warning: v1 Endpoints is deprecated in v1.33+; use discovery.k8s.io/v1 EndpointSlice
NAME                    ENDPOINTS                       AGE
products-microservice   10.1.0.66:8080,10.1.0.67:8080   24h
```

- Deleted one Pod 
```powershell
kubectl delete pod products-85d8f9f7d6-58665 -n ecommerce
 kubectl get pods -n ecommerce -l app.kubernetes.io/name=products
NAME                        READY   STATUS    RESTARTS   AGE
products-85d8f9f7d6-fg9mt   1/1     Running   0          29s
products-85d8f9f7d6-nj5pg   1/1     Running   0          3m48s
```

- Temporarily make one replica fail readiness and verify that traffic is directed only to Ready endpoints
```
kubectl apply -f manifests/products/products-deployment.yaml
kubectl get pods -n ecommerce -l app.kubernetes.io/name=products
NAME                        READY   STATUS    RESTARTS   AGE
products-686d796646-nbs2w   0/1     Running   0          43s
products-85d8f9f7d6-nj5pg   1/1     Running   0          6m20s

kubectl get endpoints products-microservice -n ecommerce
Warning: v1 Endpoints is deprecated in v1.33+; use discovery.k8s.io/v1 EndpointSlice
NAME                    ENDPOINTS        AGE
products-microservice   10.1.0.67:8080   24h
```

- Created HPA for Products
```powershell
kubectl top pods -n ecommerce
kubectl autoscale deployment products --cpu-percent=70 --min=1 --max=3 -n ecommerce
Flag --cpu-percent has been deprecated, Use --cpu with percentage or resource quantity format (e.g., '70%' for utilization or '500m' for milliCPU).
horizontalpodautoscaler.autoscaling/products autoscaled

kubectl get hpa -n ecommerce
NAME       REFERENCE             TARGETS       MINPODS   MAXPODS   REPLICAS   AGE
products   Deployment/products   cpu: 2%/70%   1         3         1          2m7s
```

- Generated traffic against the GET Products endpoint
```powershell
kubectl port-forward service/products-microservice 8080:8080 -n ecommerce
# GET http://localhost:8080/api/products
$jobs = 1..10 | ForEach-Object {
    Start-Job -ScriptBlock {
        while ($true) {
            Invoke-RestMethod -Uri "http://localhost:8080/api/products" -Method Get | Out-Null
        }
    }
}

kubectl get hpa products -n ecommerce --watch
NAME       REFERENCE             TARGETS         MINPODS   MAXPODS   REPLICAS   AGE
products   Deployment/products   cpu: 105%/70%   1         3         2          8m4s
# CPU utilization reached 105%, exceeding the 70% target defined in the HPA configuration.
# HPA automatically increased the number of Products replicas from 1 to 2 (maximum: 3) to handle the load.

Get-Job | Stop-Job
Get-Job | Remove-Job
kubectl get hpa -n ecommerce
NAME       REFERENCE             TARGETS       MINPODS   MAXPODS   REPLICAS   AGE
products   Deployment/products   cpu: 4%/70%   1         3         3          14m
# Stopped the test load and CPU drop from 134% to 4% (well below the 70% HPA target).
# HPA detected the reduced CPU usage, but the Deployment still had 3 replicas.
# The Scale-down is not immediate

kubectl get hpa -n ecommerce
NAME       REFERENCE             TARGETS       MINPODS   MAXPODS   REPLICAS   AGE
products   Deployment/products   cpu: 2%/70%   1         3         1          20m
```
### Further Exploration: Event-Driven Autoscaling with KEDA (AI-Suggested)

**KEDA (Kubernetes Event-Driven Autoscaling)** is an open-source component that extends Kubernetes autoscaling capabilities by allowing applications to scale based on external events and metrics.

Unlike the Horizontal Pod Autoscaler (HPA), which commonly uses CPU and memory metrics, KEDA enables event-driven scaling through external systems such as message brokers, databases and cloud services.

**Key concepts:**
- **Scalers:** Connect to external systems and retrieve metrics, such as the number of pending messages in a RabbitMQ queue.
- **ScaledObject:** Defines how a Kubernetes workload should scale based on those metrics.
- **Scale to zero:** Allows workloads to scale down to zero replicas when there are no events to process.

**Potential lab extension:**
- Compare CPU-based scaling with event-driven scaling.
- Implement RabbitMQ-based scaling using queue length metrics.
- Explore scale-to-zero capabilities.