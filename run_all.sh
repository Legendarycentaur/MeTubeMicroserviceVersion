#!/bin/bash

COMPOSE_DIRS=(
  "Metube.HistoryService"
  "Metube.UserService"
  "MeTube.VideoService"
  "MeTube.AzureService"
  "MeTube.GenreService"
  "MeTube.CommentsService"
  "MeTube.AuthenticationService"
  "MeTube.ApiGatewayService"
  "MeTube.WebPage"
)

for dir in "${COMPOSE_DIRS[@]}"; do
  pushd "$dir"
  docker compose up -d --build
  if [ $? -ne 0 ]; then
    popd
    exit 1
  fi
  popd
done