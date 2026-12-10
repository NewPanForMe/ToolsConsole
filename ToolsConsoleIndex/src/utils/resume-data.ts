import type { ResumeProfile, SiteConfigResponse } from '../types/site-config'

/** 每次导出重新读取后台；空数组有效，缺失配置不使用本地示例。 */
export async function loadResumeData(
  fetchConfig: () => Promise<SiteConfigResponse>,
  defaultProfile: ResumeProfile,
) {
  const config = await fetchConfig()
  if (!Array.isArray(config.projects)) throw new Error('后台项目经历配置缺失或格式错误，请在站点配置中保存后重试')
  if (!Array.isArray(config.techStack)) throw new Error('后台技术栈配置缺失或格式错误，请在站点配置中保存后重试')
  const profile = { ...defaultProfile }
  for (const key of Object.keys(profile) as (keyof ResumeProfile)[]) {
    const value = config.resumeProfile?.[key]
    if (typeof value === 'string') profile[key] = value
  }
  return { profile, projects: config.projects, skills: config.techStack }
}
