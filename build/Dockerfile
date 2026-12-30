FROM node:24-alpine

COPY ./agent/* /root/.pi/
RUN chmod -R -w /root/.pi/

RUN apk add --no-cache bash ca-certificates git ripgrep curl fd
RUN npm install -g --ignore-scripts @earendil-works/pi-coding-agent

WORKDIR /workspace
ENTRYPOINT ["pi", "--no-session"]
