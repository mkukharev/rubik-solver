#!/bin/sh
# Tests the cube, the teacher, the coach, the lessons and the text, without Unity. A word picks some: scripts/test.sh Coach
set -eu
cd "$(dirname "$0")/.."
dotnet build tests/cube -c Release -v q -nologo -clp:ErrorsOnly
dotnet tests/cube/bin/Release/net10.0/cube.dll "$@"
