# RaceDayMVC - Part 3

This is the MVC web application front-end for the RaceDay platform. It consumes the Part 2 RESTful API, implements session-based authentication with role-based interfaces for Organisers and Participants, and is containerized using Docker.

## Prerequisites

Before running this application, ensure you have the following installed and running:
1. **Docker Desktop** (Must be running in the background).
2. **The Part 2 API** must be running locally (e.g., `https://localhost:7000`). 

## Docker Setup and Run Instructions

To run this application inside a Docker container, follow these steps:

1. Open a terminal (Command Prompt or PowerShell) and navigate to the root folder of this project (where this `README.md` and the `.sln` file are located).

2. Build the Docker image using the following command:
   ```bash
   docker build -t racedaymvc -f RaceDayMVC/Dockerfile .
