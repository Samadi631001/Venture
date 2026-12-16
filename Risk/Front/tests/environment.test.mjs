import { readFileSync } from 'node:fs';
import { test } from 'node:test';
import assert from 'node:assert/strict';
import { runInNewContext } from 'node:vm';
import ts from 'typescript';

for (const production of [false, true]) {
  const file = production ? 'environment.prod.ts' : 'environment.ts';
  test(file + ' exposes the shared endpoint and authentication contract', () => {
    const origin = 'https://risk.example.invalid';
    const source = readFileSync(new URL('../src/environments/' + file, import.meta.url), 'utf8');
    const { outputText } = ts.transpileModule(source, { compilerOptions: { module: ts.ModuleKind.CommonJS } });
    const exports = {};
    runInNewContext(outputText, { exports, window: { location: { origin } } });
    const env = exports.environment;
    assert.equal(env.production, production);
    assert.equal(env.ssoAuthenticationFlow, 'code');
    assert.equal(env.selfEndpoint, origin);
    assert.equal(env.auth.redirectPath, '/#/challenge');
    assert.ok(env.auth.sessionCheckIntervalMs > 0);
    assert.match(env.auth.scope, /\bRiskApi\b/);
    for (const field of ['appVersion','systemGuid','boardCategoryGuid','defaultFollowerGuid','defaultFollowerPositionGuid','committeeGuid']) {
      assert.equal(typeof env[field], 'string', field);
    }
    const [service, users, identity, files] = env.apiEndpoints;
    for (const [key, base] of Object.entries({Service: service, UserManagement: users, Identity: identity, FileManagement: files})) {
      const method = 'get' + key + 'Url';
      assert.equal(env[method], exports[method]);
      assert.equal(env[method](), new URL('/api/', base).href);
    }
    assert.equal(env.getLoginUrl(), new URL('/connect/token', identity).href);
  });
}

// Optional local comparison. Parse declarations only, without running the reference project.
if (process.env.MEETING_FRONT) {
  const { join } = await import('node:path');
  function shape(path) {
    const source = ts.createSourceFile('environment.ts', readFileSync(path, 'utf8'), ts.ScriptTarget.Latest);
    const keys = value => ts.isObjectLiteralExpression(value)
      ? value.properties.map(p => [p.name?.getText(source), p.initializer ? keys(p.initializer) : []])
      : [];
    return source.statements.flatMap(s => {
      if (ts.isFunctionDeclaration(s)) return [['function', s.name.text, s.parameters.length]];
      if (!ts.isVariableStatement(s)) return [];
      return s.declarationList.declarations.map(d => [d.name.getText(source), keys(d.initializer)]);
    });
  }
  for (const file of ['environment.ts', 'environment.prod.ts']) {
    test(file + ' matches MeetingManagement declarations and nested keys', () => {
      assert.deepEqual(shape(new URL('../src/environments/' + file, import.meta.url)),
        shape(join(process.env.MEETING_FRONT, 'src', 'environments', file)));
    });
  }
}

if (process.env.MEETING_FRONT) {
  const { join } = await import('node:path');
  test('API includes the configuration keys used by MeetingManagement', () => {
    function keys(path) {
      const result = ts.parseConfigFileTextToJson('appsettings.json', readFileSync(path, 'utf8'));
      assert.ok(!result.error, 'Cannot parse appsettings');
      const visit = (value, prefix = '') => Object.entries(value).flatMap(([key, child]) =>
        child && typeof child === 'object' && !Array.isArray(child)
          ? visit(child, prefix + key + ':') : [prefix + key]);
      return visit(result.config);
    }
    const reference = keys(join(process.env.MEETING_FRONT, '..', 'MeetingManagement.Presentation.Api', 'appsettings.json'));
    const risk = keys(new URL('../../RiskManagement.Presentation.Api/appsettings.json', import.meta.url));
    assert.deepEqual(reference.filter(k => !risk.includes(k)), []);
  });
}
