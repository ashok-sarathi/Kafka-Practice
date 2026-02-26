docker compose up -d
docker exec -it -w /opt/kafka/bin broker sh
./kafka-topics.sh --create --topic my-topic --bootstrap-server broker:29092
