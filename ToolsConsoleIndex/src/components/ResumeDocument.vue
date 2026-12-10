<script setup lang="ts">
import { computed } from 'vue'
import type { ResumeProfile, TechStackItem, ProjectItem } from '../types/site-config'
const props = defineProps<{ profile: ResumeProfile; skills: TechStackItem[]; projects: ProjectItem[] }>()
const sortedProjects = computed(() => [...props.projects].sort((a, b) => (a.sortOrder ?? 0) - (b.sortOrder ?? 0)))
</script>

<template>
  <div class="resume-document">
    <header>
      <p class="eyebrow">PERSONAL RESUME</p>
      <h1>{{ profile.name || '个人简历' }}</h1>
      <p class="job">{{ profile.title }}</p>
      <p class="contact">{{ [profile.email, profile.phone, profile.location].filter(Boolean).join(' · ') }}</p>
      <a href="https://tunn.work">个人主页 · tunn.work</a>
    </header>
    <section v-if="profile.summary">
      <h2>个人简介</h2>
      <p>{{ profile.summary }}</p>
    </section>
    <section v-if="skills.length">
      <h2>技术栈</h2>
      <article v-for="skill in skills" :key="skill.id" class="skill">
        <h3>{{ skill.name }}</h3>
        <p>{{ skill.description }}</p>
        <p v-if="skill.tags?.length" class="muted">{{ skill.tags.join(' / ') }}</p>
      </article>
    </section>
    <section v-if="sortedProjects.length">
      <h2>项目经历</h2>
      <article v-for="project in sortedProjects" :key="project.id" class="project">
        <h3>{{ project.name }}</h3>
        <p class="muted">{{ [project.period, project.role, project.company].filter(Boolean).join(' · ') }}</p>
        <p>{{ project.description }}</p>
        <p v-if="project.technologies?.length"><strong>技术：</strong>{{ project.technologies.join(' / ') }}</p>
        <h4 v-if="project.responsibilities?.length">主要职责</h4>
        <ul><li v-for="(text, index) in project.responsibilities" :key="index">{{ text }}</li></ul>
        <h4 v-if="project.achievements?.length">项目成果</h4>
        <ul><li v-for="(text, index) in project.achievements" :key="index">{{ text }}</li></ul>
      </article>
    </section>
    <footer>更多个人介绍、技术分享与项目经历，请访问 <a href="https://tunn.work">https://tunn.work</a></footer>
  </div>
</template>

<style scoped>
.resume-document { width: 690px; padding: 8px; background: white; color: #233044; font: 13px/1.7 "Microsoft YaHei", "PingFang SC", sans-serif; overflow-wrap: anywhere; }
header { padding-bottom: 22px; border-bottom: 3px solid #26735e; }
.eyebrow { color: #26735e; font-size: 10px; letter-spacing: 3px; }
h1 { margin: 6px 0; font-size: 30px; line-height: 1.4; }
.job { font-size: 17px; margin: 0; }
.contact, .muted { color: #596579; }
a { color: #26735e; text-decoration: none; }
h2 { font-size: 18px; border-bottom: 1px solid #ccd9d3; color: #26735e; padding-bottom: 6px; margin: 24px 0 12px; break-after: avoid; }
h3 { font-size: 15px; margin: 14px 0 4px; break-after: avoid; }
h4 { margin: 10px 0 4px; font-size: 13px; break-after: avoid; }
p { margin: 5px 0; white-space: pre-line; }
ul { padding-left: 20px; margin: 4px 0; }
header, footer, p, li, .skill { break-inside: avoid; page-break-inside: avoid; }
.project { padding-bottom: 12px; border-bottom: 1px solid #e5e9ed; }
footer { margin-top: 24px; padding-top: 12px; border-top: 1px solid #ccd9d3; font-size: 11px; color: #596579; }
</style>
