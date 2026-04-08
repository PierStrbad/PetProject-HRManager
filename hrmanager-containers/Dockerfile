FROM ubuntu:25.04
EXPOSE 8080

RUN apt-get update && \
    apt-get install -y git make build-essential libcurl4-openssl-dev nano
    
COPY ./HTTPServWithC /home/ubuntu
WORKDIR /home/ubuntu/Server

CMD ["make"]