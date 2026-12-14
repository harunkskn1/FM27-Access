const {spawnSync} = require('node:child_process');
const {createHash} = require('node:crypto');
const {readFileSync} = require('node:fs');
const path = require('node:path');

const checkout = path.resolve(__dirname, '..');
const [distribution, version, commit] = process.argv.slice(2);
const repo = 'harunkskn1/FM27-Access';
const tag = `v${version}`;
const gh = 'C:/Program Files/GitHub CLI/gh.exe';

function run(command, args, {stream = false, missing} = {}) {
    const result = spawnSync(command, args, {
        encoding: 'utf8',
        maxBuffer: 16 * 1024 * 1024,
        stdio: stream ? ['ignore', 'inherit', 'inherit'] : ['ignore', 'pipe', 'pipe'],
    });
    const step = `${path.basename(command)} ${args[0] === '-C' ? args[2] : args.slice(0, 2).join(' ')}`;
    if (result.error) throw new Error(`${step}: ${result.error.message}`);
    if (result.status !== 0) {
        const error = result.stderr?.trim();
        if (result.status === 1 && error && missing?.test(error)) return null;
        throw new Error(`${step}: ${error || result.signal || `exit ${result.status}`}`);
    }
    return result.stdout?.trim();
}
const git = (...args) => run('git', ['-C', checkout, ...args]);
const github = (...args) => run(gh, args);
const api = (endpoint) => JSON.parse(github('api', endpoint));
const githubWrite = (...args) => run(gh, args, {stream: true});
const readAsset = (name) => readFileSync(path.join(distribution, name));
const sha256 = (data) => createHash('sha256').update(data).digest('hex');

function tagCommit({object}) {
    // The commits endpoint includes a file diff. Git objects only return ref and tag metadata.
    for (let depth = 0; object?.type === 'tag' && depth < 5; depth++) {
        if (!/^[a-f0-9]{40}$/.test(object.sha)) throw new Error('Invalid tag object.');
        object = api(`repos/${repo}/git/tags/${object.sha}`).object;
    }
    if (object?.type !== 'commit' || !/^[a-f0-9]{40}$/.test(object.sha)) {
        throw new Error('Release tag does not resolve to a commit.');
    }
    return object.sha;
}

function verifyLocal() {
    if (process.argv.length !== 5 || !distribution || !path.isAbsolute(distribution)
        || !/^(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)$/.test(version)
        || !/^[0-9a-f]{40}$/.test(commit)) {
        throw new Error('Invalid stable release parameters.');
    }
    const info = JSON.parse(readAsset('build-info.json').toString('utf8').replace(/^\uFEFF/, ''));
    if (info.commit !== commit || info.version !== version || info.runId !== 'local'
        || info.sourceDirty !== false || info.configuration !== 'Release' || info.developerTools !== false) {
        throw new Error('The distribution does not match the clean local Release build.');
    }
    const required = new Set([
        'FM27Access-Installer.exe', 'FM27Access-Installer.json', `FM27Access-v${version}.zip`,
        `FM27Access-v${version}-source.zip`, 'FM27Access-UserGuide.html',
        'FM27Access-Manifest.json', 'build-info.json',
    ]);
    const sums = readAsset('SHA256SUMS.txt');
    const assets = new Map();
    for (const line of sums.toString('utf8').replace(/^\uFEFF/, '').trim().split(/\r?\n/)) {
        const match = line.match(/^([a-f0-9]{64})  ([A-Za-z0-9._+-]+)$/);
        if (!match) throw new Error('Invalid checksum entry.');
        const [, digest, name] = match;
        if (!required.has(name) || assets.has(name) || sha256(readAsset(name)) !== digest) throw new Error(`Modified asset: ${name}`);
        assets.set(name, digest);
    }
    if (assets.size !== required.size || git('rev-parse', 'HEAD') !== commit || git('status', '--porcelain')) {
        throw new Error('The approved checkout or distribution has changed.');
    }
    assets.set('SHA256SUMS.txt', sha256(sums));
    return assets;
}

function publish(assets) {
    if (api('user').login !== 'harunkskn1') throw new Error('Sign in to GitHub CLI as harunkskn1.');
    const existingRepo = run(gh, ['api', `repos/${repo}`, '--jq', '.full_name'], {missing: /^gh:.*\(HTTP 404\)$/i});
    if (existingRepo !== repo) throw new Error('The independent repository could not be verified.');
    const repository = JSON.parse(github('repo', 'view', repo, '--json', 'nameWithOwner,visibility,isEmpty'));
    if (repository.nameWithOwner !== repo || repository.visibility !== 'PUBLIC') throw new Error('Unexpected repository.');
    const tagRefs = api(`repos/${repo}/git/matching-refs/tags/${tag}`);
    const existingTag = tagRefs.find(({ref}) => ref === `refs/tags/${tag}`);
    if (existingTag && tagCommit(existingTag) !== commit) {
        throw new Error(`${tag} başka bir Git kaydına ait. Yeni bir sürüm numarası kullanın.`);
    }
    const releaseArgs = ['release', 'view', tag, '--repo', repo, '--json', 'databaseId,isDraft'];
    const existingRelease = run(gh, releaseArgs, {missing: /^(?:gh:.*\(HTTP 404\)|release not found(?: \(HTTP 404\))?)$/i});
    if (existingRelease) {
        const {databaseId} = JSON.parse(existingRelease);
        const release = api(`repos/${repo}/releases/${databaseId}`);
        if (release.tag_name !== tag || release.target_commitish !== commit || release.prerelease !== false) {
            throw new Error(`${tag} için mevcut GitHub yayını bu pakete ait değil.`);
        }
    }
    const remoteHead = api(`repos/${repo}/branches/main`).commit.sha;
    if (!/^[a-f0-9]{40}$/.test(remoteHead)) throw new Error('Could not verify the remote main commit.');
    if (remoteHead !== commit) {
        // Git's ordinary push is the authoritative fast-forward check. A compare
        // API call cannot resolve a commit until that commit exists remotely.
        run('git', ['-C', checkout, '-c', 'credential.helper=', '-c', `credential.helper=!"${gh}" auth git-credential`,
            'push', `https://github.com/${repo}.git`, `${commit}:refs/heads/main`], {stream: true});
    }
    if (api(`repos/${repo}/branches/main`).commit.sha !== commit) throw new Error('Remote main differs from the approved commit.');
    if (!existingRelease) {
        githubWrite('release', 'create', tag, '--repo', repo, '--draft', '--target', commit, '--title', `FM27 Access ${version}`,
            '--notes', `See the changelog for FM27 Access ${version}: https://github.com/${repo}/blob/${commit}/CHANGELOG.md`);
    }
    const release = JSON.parse(github(...releaseArgs));
    const endpoint = `repos/${repo}/releases/${release.databaseId}`;
    let manifest = api(endpoint);
    if (manifest.tag_name !== tag || manifest.target_commitish !== commit || manifest.prerelease !== false) {
        throw new Error('Release identity differs from the approved release.');
    }
    if (manifest.draft) {
        const existing = new Set();
        const incomplete = [];
        for (const asset of manifest.assets) {
            if (!assets.has(asset.name) || existing.has(asset.name)) throw new Error(`Unexpected release asset: ${asset.name}`);
            existing.add(asset.name);
            if (asset.state === 'starter' && asset.size === 0 && !asset.digest && Number.isSafeInteger(asset.id) && asset.id > 0) {
                incomplete.push(asset);
            } else if (asset.state !== 'uploaded' || asset.digest !== `sha256:${assets.get(asset.name)}`) {
                throw new Error(`Existing asset does not match the approved file: ${asset.name}`);
            }
        }
        for (const {id, name} of incomplete) {
            githubWrite('api', '--method', 'DELETE', `repos/${repo}/releases/assets/${id}`);
            existing.delete(name);
        }
        for (const name of assets.keys()) {
            if (!existing.has(name)) {
                console.log(`Uploading ${name}`);
                githubWrite('release', 'upload', tag, '--repo', repo, path.join(distribution, name));
            }
        }
        manifest = api(endpoint);
    }
    if (manifest.assets.length !== assets.size || new Set(manifest.assets.map(({name}) => name)).size !== assets.size ||
        manifest.assets.some(({name, digest, state}) =>
            state !== 'uploaded' || !assets.has(name) || digest !== `sha256:${assets.get(name)}`)) {
        throw new Error('Remote asset digests are incomplete or different.');
    }
    if (manifest.draft) githubWrite('release', 'edit', tag, '--repo', repo, '--draft=false', '--prerelease=false', '--latest');
    const catalog = api(endpoint);
    if (catalog.tag_name !== tag || catalog.draft || catalog.prerelease !== false ||
        tagCommit(api(`repos/${repo}/git/ref/tags/${tag}`)) !== commit) {
        throw new Error('Stable release verification failed.');
    }
    const latest = api(`repos/${repo}/releases/latest`);
    if (latest.tag_name !== tag || latest.draft || latest.prerelease) {
        throw new Error('This release is not listed as the latest stable release.');
    }
    console.log(`Verified stable release: ${catalog.html_url}`);
}

try {
    const assets = verifyLocal();
    publish(assets);
} catch (error) {
    console.error(error.message);
    process.exitCode = 1;
}
