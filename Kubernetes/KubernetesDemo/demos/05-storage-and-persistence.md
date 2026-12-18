# Storage and Persistence

## Steps

- Got available StorageClasses
```powershell
kubectl get storageclass
NAME                 PROVISIONER          RECLAIMPOLICY   VOLUMEBINDINGMODE   ALLOWVOLUMEEXPANSION   AGE
hostpath (default)   docker.io/hostpath   Delete          Immediate           false                  23h
```

- Created a PersistentVolumeClaim (PVC: a request for storage made by an application to Kubernetes)
```powershell 
kubectl apply -f manifests/users/postgres-pvc.yaml
kubectl get pvc -n ecommerce
NAME           STATUS   VOLUME                                     CAPACITY   ACCESS MODES   STORAGECLASS   VOLUMEATTRIBUTESCLASS   AGE
postgres-pvc   Bound    pvc-3ea186f1-9a92-4315-b4e3-73a381e4b393   1Gi        RWO            hostpath       <unset>                 15s

kubectl get pv
NAME                                       CAPACITY   ACCESS MODES   RECLAIM POLICY   STATUS   CLAIM                    STORAGECLASS   VOLUMEATTRIBUTESCLASS   REASON   AGE
pvc-3ea186f1-9a92-4315-b4e3-73a381e4b393   1Gi        RWO            Delete           Bound    ecommerce/postgres-pvc   hostpath       <unset>                          90s

kubectl apply -f manifests/users/postgres-deployment.yaml
kubectl get pods -n ecommerce
NAME                        READY   STATUS    RESTARTS       AGE
mongodb-686cf4594c-ld9p5    1/1     Running   1 (124m ago)   18h
mysql-cbf7cc7d-fkrdx        1/1     Running   1 (124m ago)   19h
orders-6b868c76dd-4sfnp     1/1     Running   0              36m
postgres-5f768d5ffb-7t4wv   1/1     Running   1 (4s ago)     7s
products-68c55cb7f8-c4p8j   1/1     Running   1 (124m ago)   19h
rabbitmq-7db45bc5cf-gz8pn   1/1     Running   1 (124m ago)   20h
redis-79fcc46b5f-t7vw8      1/1     Running   1 (124m ago)   18h
users-8665bf67b4-7wl5q      1/1     Running   0              62m
users-8665bf67b4-whxv8      1/1     Running   0              62m

kubectl logs deployment/postgres -n ecommerce
...
/usr/local/bin/docker-entrypoint.sh: running /docker-entrypoint-initdb.d/bd-init.sql
CREATE DATABASE
You are now connected to database "ecommerceusers" as user "postgres".
CREATE TABLE
INSERT 0 2
...
LOG:  database system is ready to accept connections

kubectl exec deployment/postgres -n ecommerce -- psql -U postgres -d ecommerceusers -c 'SELECT * FROM public."Users";'
                UserId                |            ExternalUserId            | UserName |          Email           | Gender 
--------------------------------------+--------------------------------------+----------+--------------------------+--------
 93b4eeb8-c985-4696-8989-a901c45fcf36 | 0d260ed8-84a3-40a0-b401-352b1ea7e6d7 | John Doe | john@josecarlosroman.com | Male
 4d9353f0-2c91-4535-b52d-cde3a2efd077 | 2be8701b-3330-4595-89ed-ef1948cc11ee | Jane Doe | jane@josecarlosroman.com | Female
```

- Restarted the database Pod to verify that data persists
``` powershell
kubectl delete pod -l app.kubernetes.io/name=postgres -n ecommerce
kubectl get pods -n ecommerce -l app.kubernetes.io/name=postgres
NAME                        READY   STATUS    RESTARTS   AGE
postgres-7b695d7bdd-vwr2c   1/1     Running   0          36s

kubectl exec deployment/postgres -n ecommerce -- psql -U postgres -d ecommerceusers -c 'SELECT * FROM public."Users";'
                UserId                |            ExternalUserId            | UserName |          Email           | Gender 
--------------------------------------+--------------------------------------+----------+--------------------------+--------
 93b4eeb8-c985-4696-8989-a901c45fcf36 | 0d260ed8-84a3-40a0-b401-352b1ea7e6d7 | John Doe | john@josecarlosroman.com | Male
 4d9353f0-2c91-4535-b52d-cde3a2efd077 | 2be8701b-3330-4595-89ed-ef1948cc11ee | Jane Doe | jane@josecarlosroman.com | Female
```