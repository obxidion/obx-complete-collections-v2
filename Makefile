export VERSION := 1.0.0.0
export GITHUB_REPO := obxidion/obx-complete-collections-v2
export FILE := obx-complete-collections-v2-${VERSION}.zip

build:
	dotnet build Jellyfin.Plugin.AutoCollections/Jellyfin.Plugin.AutoCollections.csproj -c Release

zip:
	zip "${FILE}" Jellyfin.Plugin.AutoCollections/bin/Release/net10.0/Jellyfin.Plugin.ObxCompleteCollectionsV2.dll

csum:
	md5sum "${FILE}"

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