# Configuration and Secrets

## Concepts
- **ConfigMap:** non-confidential configuration, supplied as environment variables or mounted files.
- **Secret:** intended for confidential values (Kubernetes Secret data is base64-encoded)

## Steps

- Provided values to evironment variables via ConfigMap and Secret
- Important: Secrets are commited to Git for demo purposes only!!!
```
# Users: created configmap for no-sensitive info (POSTGRES_HOST, POSTGRES_PORT, POSTGRES_DATABASE)
# Users: created sercret for sensitive info (POSTGRES_USERNAME, POSTGRES_PASSWORD)
kubectl apply -f manifests/users/users-configmap.yaml
kubectl apply -f manifests/users/users-secret.yaml
kubectl apply -f manifests/users/users-deployment.yaml
```

- Pod's declared environment
```powershell
kubectl describe deployment users -n ecommerce
...
Environment Variables from:
      users-config  ConfigMap  Optional: false
      users-secret  Secret     Optional: false
...
```
- Changed POSTGRES_PORT to 5433
``` powershell
kubectl apply -f manifests/users/users-configmap.yaml
kubectl get configmap users-config -n ecommerce -o yaml
...
POSTGRES_PORT: "5433"
...

kubectl exec deployment/users -n ecommerce -- printenv POSTGRES_PORT
5432
# Updating a ConfigMap does not automatically update environment variables in running Pods
# Therefore, we need to restart the Deployment to apply the updated configuration
kubectl rollout restart deployment/users -n ecommerce
kubectl exec deployment/users -n ecommerce -- printenv POSTGRES_PORT
5433
```

- Repeated the same process for Products and Orders