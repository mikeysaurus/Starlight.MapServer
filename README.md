Documentation:<br>
https://spacestation14.com/SS14.MapServer/quickstart.html


If using POST /api/Map/sync, you need to pass raw map filenames (not prototype map definitions)
Refer to filenames in /Resources/Maps/_Starlight/, subdirs Stations & Centcomms

Maps are typically just the Mapname.yaml, ex Oasis.yml. Gets passed through to Content.MapRenderer as
"bin\Content.MapRenderer\Content.MapRenderer.exe --format webp --viewer -f Oasis.yml"
