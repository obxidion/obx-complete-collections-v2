export VERSION := 1.0.2.0
export GITHUB_REPO := obxidion/obx-complete-collections-v2
export FILE := obx-complete-collections-v2-${VERSION}.zip
export VERSION_10_11 := 1.0.1.0
export FILE_10_11 := obx-complete-collections-v2-${VERSION_10_11}.zip

build:
	dotnet build Jellyfin.Plugin.AutoCollections/Jellyfin.Plugin.AutoCollections.csproj -c Release

zip:
	zip "${FILE}" Jellyfin.Plugin.AutoCollections/bin/Release/net10.0/Jellyfin.Plugin.ObxCompleteCollectionsV2.dll

csum:
	md5sum "${FILE}"

zip-catalog-12:
	mkdir -p releases
	zip -j "releases/${FILE}" Jellyfin.Plugin.AutoCollections/bin/Release/net10.0/Jellyfin.Plugin.ObxCompleteCollectionsV2.dll

csum-catalog-12:
	md5sum "releases/${FILE}"

zip-10-11:
	mkdir -p releases
	zip -j "releases/${FILE_10_11}" Jellyfin.Plugin.AutoCollections/bin/Release/net9.0/Jellyfin.Plugin.ObxCompleteCollectionsV2.dll

csum-10-11:
	md5sum "releases/${FILE_10_11}"

create-tag:
	git tag ${VERSION}
	git push origin ${VERSION}

create-gh-release:
	gh release create ${VERSION} "${FILE}" --generate-notes --verify-tag

update-version:
	node scripts/update-version.js

update-manifest:
	node scripts/validate-and-update-manifest.js

push-manifest:
	git commit -m 'new release' manifest.json
	git push origin main

release: update-version build zip create-tag create-gh-release update-manifest push-manifest