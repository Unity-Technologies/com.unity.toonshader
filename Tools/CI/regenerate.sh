#!/usr/bin/env bash
cd "$(dirname "$0")/../.."
dotnet run --project Tools/CI/UnityToonShader.Cookbook.csproj
