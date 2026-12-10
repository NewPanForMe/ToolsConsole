import { createApp, nextTick } from 'vue'
import ResumeDocument from '../components/ResumeDocument.vue'
import { prepareResumePagination } from './resume-pagination'
import type { ResumeProfile, TechStackItem, ProjectItem } from '../types/site-config'

export async function exportResume(profile: ResumeProfile, skills: TechStackItem[], projects: ProjectItem[]) {
  const { default: html2pdf } = await import('html2pdf.js')
  const host = document.createElement('div')
  host.style.cssText = 'position:fixed;left:0;top:0;z-index:-1000;width:706px;pointer-events:none;'
  document.body.appendChild(host)
  const app = createApp(ResumeDocument, { profile, skills, projects })
  try {
    app.mount(host)
    await nextTick()
    await document.fonts.ready
    prepareResumePagination(host.firstElementChild as HTMLElement)
    const name = (profile.name || '个人').replace(/[\\/:*?"<>|]/g, '_')
    const options = {
      margin: 12,
      filename: name + '-简历.pdf',
      image: { type: 'jpeg' as const, quality: 0.98 },
      html2canvas: { scale: 2, backgroundColor: '#ffffff', windowWidth: 800 },
      jsPDF: { unit: 'mm' as const, format: 'a4', orientation: 'portrait' as const },
      pagebreak: { mode: ['css', 'legacy'], avoid: ['p', 'li', '.resume-line', '.skill', 'header', 'footer', 'h1', 'h2', 'h3', 'h4'] },
      enableLinks: true,
    }
    await html2pdf().set(options).from(host.firstElementChild as HTMLElement).save()
  } finally {
    app.unmount()
    host.remove()
  }
}
