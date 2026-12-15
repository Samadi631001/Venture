import { readFileSync } from 'node:fs';
import { test } from 'node:test';
import assert from 'node:assert/strict';

const read = path => readFileSync(new URL(path, import.meta.url), 'utf8');
const app = path => read('../src/app/' + path);
const routes = app('app.routes.ts');
const pages = app('app-shell/menu.ts').split('\n')
  .filter(line => line.includes('"path"'))
  .map(line => JSON.parse(line.trim().replace(/,$/, '')));
const api = read('../../../ApiRoutes.csv').trim().split(/\r?\n/).slice(1)
  .map(line => line.split(',')[2].split('/').slice(2,4));
const base = app('services/framework-services/service.base.ts');
const shell = app('app-shell/app-shell.ts') + app('app-shell/risk/risk-page.ts');

test('Each domain controller has one menu entry and a lazy route', () => {
  const names = [...new Set(api.map(([name]) => name))].filter(n => n !== 'RiskAccess');
  assert.deepEqual(pages.map(p => p.name).sort(), names.sort());
  assert.equal(new Set(pages.map(p => p.path)).size, pages.length);
  for (const {path, name} of pages) {
    const route = routes.split('\n').find(line => line.includes("'" + path + "'"));
    assert.ok(route?.includes(name + 'Component'), name);
  }
});

test('Each API operation has a matching service URL', () => {
  for (const [name, action] of api) {
    if (name === 'RiskAccess') {
      assert.ok(shell.includes('RiskAccess/' + action), action);
      continue;
    }
    const {path} = pages.find(p => p.name === name);
    const service = app('services/' + path + '.service.ts');
    assert.match(service, new RegExp("super\\s*\\(\\s*['\"]" + name + "['\"]"), name);
    assert.ok((base + service).includes('/' + action), name + '/' + action);
  }
});

test('Each menu entry owns its template, styles and form configuration', () => {
  for (const {path, name} of pages) {
    const folder = routes.match(new RegExp("import\\('([^']+/" + path + ")'"))[1].slice(2);
    const source = app(folder + '.ts');
    assert.ok(app(folder + '.html').trim(), name);
    app(folder + '.css');
    if (name === 'RiskAnalysisLog') continue;
    assert.match(source, /initializeForm\(/, name);
    assert.match(source, /setupComponent\(/, name);
    assert.match(source, /FormBuilder/, name);
  }
});
