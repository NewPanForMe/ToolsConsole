import test from 'node:test'
import assert from 'node:assert/strict'
import { loadResumeData } from '../src/utils/resume-data.ts'

const profile = { name: '姓名', title: '', email: '', phone: '', location: '', summary: '' }
test('each export fetches again and preserves empty backend lists', async () => {
  let calls = 0
  const fetchConfig = async () => {
    calls++
    return { projects: [], techStack: [], resumeProfile: { ...profile, name: '后台姓名' + calls } }
  }
  const first = await loadResumeData(fetchConfig, profile)
  const second = await loadResumeData(fetchConfig, profile)
  assert.equal(calls, 2)
  assert.equal(first.profile.name, '后台姓名1')
  assert.equal(second.profile.name, '后台姓名2')
  assert.deepEqual(second.projects, [])
  assert.deepEqual(second.skills, [])
})
test('missing projects and request failures prevent export data creation', async () => {
  await assert.rejects(loadResumeData(async () => ({ techStack: [] }), profile), /项目经历配置缺失/)
  await assert.rejects(loadResumeData(async () => { throw new Error('HTTP 503') }, profile), /HTTP 503/)
})
