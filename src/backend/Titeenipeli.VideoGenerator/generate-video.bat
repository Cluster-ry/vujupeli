@echo off
ffmpeg -framerate %1 -i "%2\%%07d.png" -q:v 3 -c:v libx264 -pix_fmt yuv420p -an "%3"