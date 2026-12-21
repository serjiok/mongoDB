docker compose up -d
docker exec -it mongo1 mongosh -u admin -p '123456789' --authenticationDatabase admin 

rs.initiate({
  _id: "rs0",
  members: [
    { _id: 0, host: "mongo1:27017", priority: 2 },
    { _id: 1, host: "mongo2:27018", priority: 1 },
    { _id: 2, host: "mongo3:27019", priority: 1 }
  ]
})

use Lab5db;

db.createUser({
  user: "appuser",
  pwd: "0987654321",
  roles: [
    { role: "readWrite", db: "Lab5db" }
  ]
});

Добавьте в C:\Windows\System32\drivers\etc\hosts (Windows) или /etc/hosts (Linux/Mac)

127.0.0.1 mongo1 mongo2 mongo3

