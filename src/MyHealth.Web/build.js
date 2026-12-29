// Builds wwwroot from content/ and the pinned client libraries. wwwroot is generated: do not edit it.
const fs = require('node:fs');
const path = require('node:path');
const browserify = require('browserify');
const esbuild = require('esbuild');
const sass = require('sass');

// Order matters: each library comes after the ones it depends on.
const libraries = [
    'node_modules/jquery/dist/jquery.js',
    'node_modules/angular/angular.js',
    'node_modules/angular-ui-router/release/angular-ui-router.js',
    'node_modules/chart.js/Chart.js',
    'node_modules/bootstrap/dist/js/bootstrap.js',
    'node_modules/hammerjs/hammer.js',
    'node_modules/angular-animate/angular-animate.js',
    'node_modules/angular-ui-bootstrap/ui-bootstrap-tpls.js',
    // Vendored: npm has no 0.4.18, the version Bower resolves for this UI.
    'content/vendor/angularjs-toaster/toaster.js'
];

const stylesheets = ['public-site', 'private-site', 'appointments-site'];

async function build() {
    fs.rmSync('wwwroot', { recursive: true, force: true });
    copyStaticFiles();
    writeScriptWithMinified('wwwroot/lib/js/lib', concatenate(libraries));
    writeScriptWithMinified('wwwroot/js/site', concatenate(siteScripts()));
    write('wwwroot/app/app.js', await bundleApp());
    stylesheets.forEach(compileStylesheet);
}

function copyStaticFiles() {
    copyMatching('content/images', 'wwwroot/images', /\.(png|jpg)$/);
    copyMatching('content/fonts', 'wwwroot/fonts', /\.(eot|ttf|woff|svg)$/);
    copyMatching('content/app', 'wwwroot/app', /\.html?$/);
    fs.copyFileSync('content/images/favicon.ico', 'wwwroot/favicon.ico');
}

function copyMatching(from, to, pattern) {
    const isWanted = (file) => fs.statSync(file).isDirectory() || pattern.test(file);
    fs.cpSync(from, to, { recursive: true, filter: isWanted });
}

function siteScripts() {
    return fs.readdirSync('content/js', { recursive: true })
        .filter((file) => file.endsWith('.js'))
        .sort()
        .map((file) => path.join('content/js', file));
}

function concatenate(files) {
    return files.map(readWithoutByteOrderMark).join('\n');
}

function readWithoutByteOrderMark(file) {
    return fs.readFileSync(file, 'utf8').replace(/^\uFEFF/, '');
}

// AngularJS 1.4 cannot instantiate native classes, so the app has to be transpiled to ES5.
// Do not minify it: AngularJS injects dependencies by parameter name.
function bundleApp() {
    const bundler = browserify('./content/app/app.bootstrapper.js', { debug: true })
        .transform('babelify', { presets: ['@babel/preset-env'] });

    return new Promise((resolve, reject) => {
        bundler.bundle((error, bundle) => (error ? reject(error) : resolve(bundle)));
    });
}

function writeScriptWithMinified(target, code) {
    write(`${target}.js`, code);
    write(`${target}.min.js`, esbuild.transformSync(code, { minify: true }).code);
}

function compileStylesheet(name) {
    const source = `content/styles/${name}.scss`;
    // The 2016 stylesheets and Bootstrap 3 use Sass features that are deprecated but still compile.
    const silenceDeprecations = ['import', 'global-builtin', 'color-functions', 'slash-div', 'if-function'];
    const compile = (style) => sass.compile(source, { style, silenceDeprecations }).css;

    write(`wwwroot/css/${name}.css`, compile('expanded'));
    write(`wwwroot/css/${name}.min.css`, compile('compressed'));
}

function write(file, content) {
    fs.mkdirSync(path.dirname(file), { recursive: true });
    fs.writeFileSync(file, content);
}

build().catch((error) => {
    console.error(error);
    process.exitCode = 1;
});
