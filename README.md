# trade-code-challenge
Code Challenge for Trade interview process

# Execute
docker-compose up
docker run -v ./TradeChallenge.Tests/Integration/k6:/scripts grafana/k6 run /scripts/main.js