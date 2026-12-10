<script setup lang="ts">
import { onMounted, ref } from 'vue'
import TechStack from './components/TechStack.vue'
import ProjectExperience from './components/ProjectExperience.vue'
import siteConfigJson from './config/siteConfig.json'
import { getSiteConfigApi } from './api/siteConfig'
import { loadResumeData } from './utils/resume-data'
import type { ProjectItem, ResumeProfile, SiteConfig, SystemLink, TechStackItem } from './types/site-config'

const siteConfig = siteConfigJson as SiteConfig
const { personal, stats, socialLinks, contact, navLinks, pageTitle, skillsTitle, skillsSubtitle, projectsTitle, projectsSubtitle, contactTitle, footerText } = siteConfig
const techStack = ref<TechStackItem[]>(siteConfig.techStack)
const projects = ref<ProjectItem[]>(siteConfig.projects)
const systemLinks = ref<SystemLink[]>([])
const avatarUrl = ref('')
const avatarFailed = ref(false)
const systemMenu = ref<HTMLDetailsElement | null>(null)
const resumeProfile = ref<ResumeProfile>({
  name: personal.name, title: personal.title, email: contact.email,
  phone: '', location: contact.location, summary: personal.bio,
})
const configLoading = ref(true)
const exporting = ref(false)
const exportError = ref('')
async function downloadResume() {
  if (exporting.value || configLoading.value) return
  exporting.value = true
  exportError.value = ''
  try {
    const data = await loadResumeData(getSiteConfigApi, {
      name: personal.name, title: personal.title, email: contact.email,
      phone: '', location: contact.location, summary: personal.bio,
    })
    const { exportResume } = await import('./utils/exportResume')
    await exportResume(data.profile, data.skills, data.projects)
  } catch (error) {
    exportError.value = error instanceof Error ? error.message : '简历导出失败，请稍后重试'
  } finally {
    exporting.value = false
  }
}

const closeSystemMenu = () => {
  if (systemMenu.value) {
    systemMenu.value.open = false
  }
}

onMounted(async () => {
  try {
    const remoteConfig = await getSiteConfigApi()
    if (remoteConfig.resumeProfile) {
      for (const key of Object.keys(resumeProfile.value) as (keyof ResumeProfile)[]) {
        const value = remoteConfig.resumeProfile[key]
        if (typeof value === 'string') resumeProfile.value[key] = value
      }
    }
    if (remoteConfig.avatarUrl) {
      const apiBase = import.meta.env.VITE_API_BASE_URL || '/ToolsConsole'
      avatarUrl.value = new URL(remoteConfig.avatarUrl, new URL(apiBase, window.location.origin)).href
    }
    if (remoteConfig.techStack?.length) {
      techStack.value = remoteConfig.techStack
    }
    if (remoteConfig.projects?.length) {
      projects.value = remoteConfig.projects
    }
    if (remoteConfig.systemLinks?.length) {
      systemLinks.value = remoteConfig.systemLinks
    }
  } catch (error) {
    console.warn((error as Error).message || '站点配置加载失败，使用本地配置')
  } finally {
    configLoading.value = false
  }
})
</script>

<template>
  <div class="personal-page">
    <!-- 顶部导航 -->
    <nav class="navbar">
      <div class="nav-brand">{{ pageTitle }}</div>
      <div class="nav-actions">
        <button type="button" class="resume-export-button" :disabled="exporting || configLoading" @click="downloadResume">{{ exporting ? '正在导出…' : '简历导出' }}</button>
        <span v-if="exportError" role="alert" class="resume-export-error">{{ exportError }}</span>
        <div class="nav-links">
          <a v-for="link in navLinks" :key="link.href" :href="link.href">{{ link.name }}</a>
        </div>
        <details ref="systemMenu" class="system-menu">
          <summary class="system-menu-button">系统入口</summary>
          <div class="system-menu-panel">
            <a
              v-for="link in systemLinks"
              :key="link.href"
              :href="link.href"
              target="_blank"
              rel="noreferrer"
              @click="closeSystemMenu"
            >
              {{ link.name }}
            </a>
          </div>
        </details>
      </div>
    </nav>

    <!-- 主要内容区域 -->
    <div class="main-content">
      <!-- 个人介绍区域 -->
      <section id="about" class="about-section">
        <div class="about-container">
          <div class="avatar-section">
            <div class="avatar">
              <img v-if="avatarUrl && !avatarFailed" :src="avatarUrl" :alt="personal.name + '的头像'" class="avatar-image" @error="avatarFailed = true" />
              <div v-else class="avatar-placeholder">{{ personal.avatarText }}</div>
            </div>
            <h1 class="name">{{ personal.name }}</h1>
            <p class="title">{{ personal.title }}</p>
            <div class="social-links">
              <a v-for="link in socialLinks" :key="link.name" :href="link.url" class="social-link">{{ link.name }}</a>
            </div>
          </div>

          <div class="bio-section">
            <h2>关于我</h2>
            <p class="bio">{{ personal.bio }}</p>
            <div class="stats">
              <div v-for="(stat, index) in stats" :key="index" class="stat-item">
                <div class="stat-number">{{ stat.value }}</div>
                <div class="stat-label">{{ stat.label }}</div>
              </div>
            </div>
          </div>
        </div>
      </section>

      <!-- 技能展示区域 -->
      <section id="skills" class="skills-section">
        <div class="skills-container">
          <h2>{{ skillsTitle }}</h2>
          <p class="skills-subtitle">{{ skillsSubtitle }}</p>
          <TechStack :tech-stack="techStack" :tech-categories="siteConfig.techCategories" :colors="siteConfig.colors" />
        </div>
      </section>

      <!-- 项目经历区域 -->
      <section id="projects" class="projects-section">
        <div class="projects-container">
          <h2>{{ projectsTitle }}</h2>
          <p class="projects-subtitle">{{ projectsSubtitle }}</p>
          <ProjectExperience :projects="projects" :project-categories="siteConfig.projectCategories"
            :colors="siteConfig.colors" />
        </div>
      </section>

      <!-- 联系方式区域 -->
      <section id="contact" class="contact-section">
        <div class="contact-container">
          <h2>{{ contactTitle }}</h2>
          <div class="contact-info">
            <div class="contact-item">
              <strong>邮箱：</strong>{{ contact.email }}
            </div>
            <div class="contact-item">
              <strong>位置：</strong>{{ contact.location }}
            </div>
            <div class="contact-item">
              <strong>状态：</strong>{{ contact.status }}
            </div>
          </div>
        </div>
      </section>
    </div>

    <!-- 页脚 -->
    <footer class="footer">
      <p>{{ footerText }}</p>
      <p class="beian-row">
        <img class="beian-icon" src="./assets/pic_beian.png" alt="公安备案图标" />
        <a href="https://beian.mps.gov.cn/#/query/webSearch?code=32092202000383" rel="noreferrer"
          target="_blank">苏公网安备32092202000383号</a>
      </p>
      <p>ICP备案号：苏ICP备2024126181号-3</p>

    </footer>
  </div>
</template>

<style scoped>
.resume-export-button { border: 0; background: transparent; color: #23845c; font: inherit; cursor: pointer; white-space: nowrap; padding: 6px; }
.resume-export-button:disabled { cursor: wait; opacity: 0.5; }
.resume-export-error { font-size: 12px; color: #b42318; }
.personal-page {
  height: 100vh;
  width: 100%;
  display: flex;
  flex-direction: column;
  overflow-y: auto;
  overflow-x: hidden;
  background: linear-gradient(135deg, #e8f5e9 0%, #c8e6c9 50%, #a5d6a7 100%);
}

/* 导航栏样式 */
.navbar {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  background: rgba(255, 255, 255, 0.85);
  backdrop-filter: blur(20px);
  padding: 1rem 2rem;
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 1rem;
  box-shadow: 0 4px 30px rgba(0, 0, 0, 0.1);
  z-index: 1000;
  border-bottom: 1px solid rgba(255, 255, 255, 0.2);
}

.nav-brand {
  font-size: 1.5rem;
  font-weight: 700;
  color: #2c3e50;
  flex-shrink: 0;
  white-space: nowrap;
}

.nav-actions {
  display: flex;
  align-items: center;
  gap: 1.25rem;
  min-width: 0;
}

.nav-links {
  display: flex;
  gap: 2rem;
}

.nav-links a {
  color: #666;
  text-decoration: none;
  font-weight: 500;
  transition: color 0.3s ease;
}

.nav-links a:hover {
  color: #2ecc71;
}

.system-menu {
  position: relative;
  flex-shrink: 0;
}

.system-menu-button {
  list-style: none;
  padding: 0.35rem 0;
  color: #666;
  font-weight: 600;
  cursor: pointer;
  user-select: none;
  transition: color 0.2s ease;
}

.system-menu-button::-webkit-details-marker {
  display: none;
}

.system-menu[open] .system-menu-button,
.system-menu-button:hover {
  color: #27ae60;
}

.system-menu-panel {
  position: absolute;
  top: calc(100% + 0.65rem);
  right: 0;
  width: 190px;
  padding: 0.45rem;
  background: rgba(255, 255, 255, 0.96);
  border: 1px solid rgba(46, 204, 113, 0.18);
  border-radius: 12px;
  box-shadow: 0 16px 36px rgba(15, 40, 90, 0.16);
  backdrop-filter: blur(18px);
}

.system-menu-panel a {
  display: block;
  padding: 0.65rem 0.75rem;
  border-radius: 8px;
  color: #2c3e50;
  font-weight: 500;
  text-decoration: none;
  white-space: nowrap;
}

.system-menu-panel a:hover {
  background: #e8f5e9;
  color: #27ae60;
}

/* 主要内容区域 */
.main-content {
  flex: 1;
  margin-top: 80px;
}

/* 个人介绍区域 */
.about-section {
  padding: 4rem 2rem;
  background: linear-gradient(135deg, #f1f8e9 0%, #dcedc8 100%);
}

.about-container {
  max-width: 1200px;
  margin: 0 auto;
  display: grid;
  grid-template-columns: 1fr 2fr;
  gap: 4rem;
  align-items: center;
}

.avatar-section {
  text-align: center;
}

.avatar {
  width: 200px;
  height: 200px;
  margin: 0 auto 2rem;
  border-radius: 50%;
  overflow: hidden;
  background: linear-gradient(135deg, #2ecc71 0%, #1abc9c 100%);
  display: flex;
  align-items: center;
  justify-content: center;
  box-shadow: 0 10px 30px rgba(46, 204, 113, 0.3);
  animation: pulse 2s infinite;
  position: relative;
}

.avatar::before {
  content: '';
  position: absolute;
  top: -5px;
  left: -5px;
  right: -5px;
  bottom: -5px;
  border-radius: 50%;
  background: linear-gradient(135deg, #2ecc71 0%, #1abc9c 100%);
  z-index: -1;
  animation: pulse 2s infinite;
  opacity: 0.7;
}

@keyframes pulse {
  0% {
    transform: scale(1);
    box-shadow: 0 10px 30px rgba(46, 204, 113, 0.3);
  }

  50% {
    transform: scale(1.05);
    box-shadow: 0 15px 40px rgba(46, 204, 113, 0.4);
  }

  100% {
    transform: scale(1);
    box-shadow: 0 10px 30px rgba(46, 204, 113, 0.3);
  }
}

.avatar-placeholder {
  color: white;
  font-size: 1.2rem;
  font-weight: 600;
}

.avatar-image {
  width: 100%;
  height: 100%;
  object-fit: cover;
}

.name {
  font-size: 2.5rem;
  color: #2c3e50;
  margin-bottom: 0.5rem;
}

.title {
  font-size: 1.2rem;
  color: #2ecc71;
  margin-bottom: 1.5rem;
  font-weight: 500;
}

.social-links {
  display: flex;
  justify-content: center;
  gap: 1rem;
}

.social-link {
  padding: 0.5rem 1rem;
  background: linear-gradient(135deg, #ffffff 0%, #e8f5e9 100%);
  border-radius: 25px;
  color: #666;
  text-decoration: none;
  font-size: 0.9rem;
  transition: all 0.3s ease;
}

.social-link:hover {
  background: #2ecc71;
  color: white;
}

.bio-section h2 {
  font-size: 2rem;
  color: #2c3e50;
  margin-bottom: 1.5rem;
}

.bio {
  font-size: 1.1rem;
  line-height: 1.8;
  color: #555;
  margin-bottom: 2rem;
}

.stats {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 2rem;
}

.stat-item {
  text-align: center;
  padding: 1.5rem;
  background: linear-gradient(135deg, #ffffff 0%, #e8f5e9 100%);
  border-radius: 10px;
  animation: fadeInUp 0.6s ease-out forwards;
  opacity: 0;
  transform: translateY(20px);
}

.stat-item:nth-child(1) {
  animation-delay: 0.1s;
}

.stat-item:nth-child(2) {
  animation-delay: 0.2s;
}

.stat-item:nth-child(3) {
  animation-delay: 0.3s;
}

@keyframes fadeInUp {
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

.stat-number {
  font-size: 2.5rem;
  font-weight: 700;
  color: #2ecc71;
  margin-bottom: 0.5rem;
}

.stat-label {
  color: #666;
  font-size: 0.9rem;
}

/* 技能展示区域 */
.skills-section {
  padding: 4rem 2rem;
  background: linear-gradient(135deg, #f1f8e9 0%, #dcedc8 100%);
}

.skills-container {
  max-width: 1200px;
  margin: 0 auto;
}

.skills-container h2 {
  font-size: 2rem;
  color: #2c3e50;
  text-align: center;
  margin-bottom: 0.5rem;
}

.skills-subtitle {
  text-align: center;
  color: #666;
  margin-bottom: 3rem;
  font-size: 1.1rem;
}

/* 项目经历区域 */
.projects-section {
  padding: 4rem 2rem;
  background: linear-gradient(135deg, #e8f5e9 0%, #c8e6c9 100%);
}

.projects-container {
  max-width: 1200px;
  margin: 0 auto;
}

.projects-container h2 {
  font-size: 2rem;
  color: #2c3e50;
  text-align: center;
  margin-bottom: 0.5rem;
}

.projects-subtitle {
  text-align: center;
  color: #666;
  margin-bottom: 3rem;
  font-size: 1.1rem;
}

/* 联系方式区域 */
.contact-section {
  padding: 4rem 2rem;
  background: linear-gradient(135deg, #e8f5e9 0%, #c8e6c9 100%);
}

.contact-container {
  max-width: 800px;
  margin: 0 auto;
  text-align: center;
}

.contact-container h2 {
  font-size: 2rem;
  color: #2c3e50;
  margin-bottom: 2rem;
}

.contact-info {
  display: flex;
  justify-content: center;
  gap: 3rem;
  flex-wrap: wrap;
}

.contact-item {
  font-size: 1.1rem;
  color: #555;
}

.contact-item strong {
  color: #2c3e50;
}

/* 页脚样式 */
.footer {
  background: linear-gradient(135deg, #2e7d32 0%, #388e3c 100%);
  color: white;
  text-align: center;
  padding: 1.5rem;
  font-size: 0.9rem;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  gap: 0.45rem;
}

.footer p {
  margin: 0;
}

.footer a {
  color: inherit;
  text-decoration: none;
}

.footer a:hover {
  text-decoration: underline;
}

.beian-row {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  gap: 0.35rem;
}

.beian-icon {
  width: 16px;
  height: 16px;
  flex: 0 0 16px;
  object-fit: contain;
}

/* 响应式设计 */
@media (max-width: 768px) {
  .navbar {
    padding: 0.75rem 1rem;
  }

  .nav-brand {
    font-size: 1.15rem;
    overflow: hidden;
    text-overflow: ellipsis;
  }

  .nav-actions {
    gap: 0.75rem;
  }

  .about-container {
    grid-template-columns: 1fr;
    gap: 2rem;
    text-align: center;
  }

  .stats {
    grid-template-columns: repeat(3, 1fr);
    gap: 1rem;
  }

  .nav-links {
    display: none;
  }

  .system-menu-button {
    padding: 0.35rem 0;
    font-size: 0.9rem;
  }

  .system-menu-panel {
    right: 0;
    width: 170px;
  }

  .main-content {
    margin-top: 64px;
  }

  .about-section,
  .skills-section,
  .projects-section,
  .contact-section {
    padding: 2.5rem 1rem;
  }

  .avatar {
    width: 150px;
    height: 150px;
  }

  .name {
    font-size: 2rem;
  }

  .bio {
    font-size: 1rem;
  }

  .contact-info {
    flex-direction: column;
    gap: 1rem;
  }
}

@media (max-width: 480px) {
  .navbar {
    padding: 0.65rem 0.75rem;
  }

  .nav-brand {
    max-width: 42vw;
    font-size: 1rem;
  }

  .system-menu-button {
    padding: 0.35rem 0;
    font-size: 0.85rem;
  }

  .system-menu-panel {
    width: 155px;
  }

  .about-section,
  .skills-section,
  .projects-section,
  .contact-section {
    padding: 2rem 0.75rem;
  }

  .stats {
    grid-template-columns: 1fr;
  }

  .stat-item {
    padding: 1rem;
  }

  .stat-number {
    font-size: 2rem;
  }

  .footer {
    padding: 1.2rem 0.75rem;
    font-size: 0.82rem;
  }

  .beian-row {
    max-width: 100%;
    flex-wrap: wrap;
  }
}
</style>
