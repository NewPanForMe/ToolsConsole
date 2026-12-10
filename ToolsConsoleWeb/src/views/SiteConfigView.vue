<template>
  <div class="site-config-page">
    <t-card :bordered="false" class="toolbar-card">
      <div class="toolbar">
        <div>
          <div class="page-heading">站点配置</div>
          <div class="page-subtitle">配置 ToolsConsoleIndex 中可重复展示的内容</div>
        </div>
        <div class="spacer" />
        <t-button theme="default" :loading="loading" @click="loadAll">刷新</t-button>
        <t-button v-if="activeTab !== 'avatar'" theme="primary" :loading="saving" @click="saveActiveItems">保存当前配置</t-button>
      </div>
    </t-card>

    <t-card :bordered="false" class="list-card">
      <t-tabs v-model="activeTab">
        <t-tab-panel value="resume" label="简历信息">
          <t-form :data="resumeProfile" class="resume-form" label-align="right">
            <t-form-item v-for="field in resumeFields" :key="field.key" :label="field.label">
              <t-input v-model="resumeProfile[field.key]" :maxlength="200" />
            </t-form-item>
            <t-form-item label="个人简介">
              <t-textarea v-model="resumeProfile.summary" :autosize="{ minRows: 4, maxRows: 12 }" />
            </t-form-item>
            <t-form-item label="个人主页">https://tunn.work</t-form-item>
            <t-form-item>以上信息会公开展示在导出的简历中。修改后请点击「保存当前配置」。</t-form-item>
          </t-form>
        </t-tab-panel>
        <t-tab-panel value="avatar" label="首页头像">
          <div class="avatar-config">
            <t-image v-if="avatarUrl" :src="avatarUrl" alt="当前首页头像" fit="cover" class="avatar-preview" />
            <p v-else>尚未配置头像</p>
            <t-upload
              v-model="avatarFiles"
              theme="file-input"
              accept="image/jpeg,image/png,image/webp"
              :max="1"
              :size-limit="{ size: 2, unit: 'MB' }"
              :disabled="uploadingAvatar || loading"
              :request-method="uploadAvatar"
              :before-upload="validateAvatar"
              tips="支持 JPG、PNG、WebP，最大 2MB；上传成功后自动保存，建议使用正方形图片。"
            />
          </div>
        </t-tab-panel>
        <t-tab-panel value="techStack" label="技术栈">
          <div class="tab-actions">
            <t-button theme="primary" @click="openCreateTech">新增技术栈</t-button>
            <span class="count-text">{{ activeCountText }}</span>
          </div>
          <t-table
            :data="techStack"
            :columns="techColumns"
            :loading="loading"
            row-key="id"
            table-layout="fixed"
            hover
          >
            <template #tags="{ row }">
              <t-tag v-for="tag in row.tags" :key="tag" class="tag-item" theme="primary" variant="light">
                {{ tag }}
              </t-tag>
            </template>
            <template #operation="{ row }">
              <t-space>
                <t-button size="small" variant="text" theme="primary" @click="openEditTech(row)">编辑</t-button>
                <t-button size="small" variant="text" theme="danger" @click="removeTech(row.id)">删除</t-button>
              </t-space>
            </template>
          </t-table>
        </t-tab-panel>

        <t-tab-panel value="projects" label="项目经历">
          <div class="tab-actions">
            <t-button theme="primary" @click="openCreateProject">新增项目经历</t-button>
            <span class="count-text">{{ activeCountText }}</span>
          </div>
          <t-table
            :data="projects"
            :columns="projectColumns"
            :loading="loading"
            row-key="id"
            table-layout="fixed"
            hover
          >
            <template #technologies="{ row }">
              <t-tag v-for="tech in row.technologies" :key="tech" class="tag-item" theme="primary" variant="light">
                {{ tech }}
              </t-tag>
            </template>
            <template #operation="{ row }">
              <t-space>
                <t-button size="small" variant="text" theme="primary" @click="openEditProject(row)">编辑</t-button>
                <t-button size="small" variant="text" theme="danger" @click="removeProject(row.id)">删除</t-button>
              </t-space>
            </template>
          </t-table>
        </t-tab-panel>

        <t-tab-panel value="systemLinks" label="系统入口">
          <div class="tab-actions">
            <t-button theme="primary" @click="openCreateSystemLink">新增系统入口</t-button>
            <span class="count-text">{{ activeCountText }}</span>
          </div>
          <t-table
            :data="systemLinks"
            :columns="systemLinkColumns"
            :loading="loading"
            row-key="id"
            table-layout="fixed"
            hover
          >
            <template #operation="{ row }">
              <t-space>
                <t-button size="small" variant="text" theme="primary" @click="openEditSystemLink(row)">编辑</t-button>
                <t-button size="small" variant="text" theme="danger" @click="removeSystemLink(row.id)">删除</t-button>
              </t-space>
            </template>
          </t-table>
        </t-tab-panel>
      </t-tabs>
    </t-card>

    <t-dialog
      :visible="techDialogVisible"
      :header="editingTechId === null ? '新增技术栈' : '编辑技术栈'"
      :width="680"
      cancel-btn="取消"
      confirm-btn="确定"
      :on-cancel="closeTechDialog"
      :on-close="closeTechDialog"
      :on-confirm="submitTech"
    >
      <t-form :data="techForm" label-align="right">
        <t-form-item label="名称" required-mark>
          <t-input v-model="techForm.name" placeholder="如 Vue 3 + Vite" />
        </t-form-item>
        <t-form-item label="分类" required-mark>
          <t-select v-model="techForm.category" :options="techCategoryOptions" />
        </t-form-item>
        <t-form-item label="图标">
          <t-input v-model="techForm.icon" placeholder="如 ⚡" />
        </t-form-item>
        <t-form-item label="描述" required-mark>
          <t-textarea v-model="techForm.description" :autosize="{ minRows: 3, maxRows: 5 }" />
        </t-form-item>
        <t-form-item label="标签">
          <t-textarea
            v-model="techForm.tagsText"
            :autosize="{ minRows: 3, maxRows: 5 }"
            placeholder="每行一个标签"
          />
        </t-form-item>
      </t-form>
    </t-dialog>

    <t-dialog
      :visible="projectDialogVisible"
      :header="editingProjectId === null ? '新增项目经历' : '编辑项目经历'"
      :width="760"
      cancel-btn="取消"
      confirm-btn="确定"
      :on-cancel="closeProjectDialog"
      :on-close="closeProjectDialog"
      :on-confirm="submitProject"
    >
      <t-form :data="projectForm" label-align="right">
        <t-form-item label="项目名称" required-mark>
          <t-input v-model="projectForm.name" />
        </t-form-item>
        <t-form-item label="排序">
          <div>
            <t-input-number v-model="projectForm.sortOrder" :decimal-places="0" :min="-2147483648" :max="2147483647" />
            <p class="count-text">数值越小越靠前，默认 0；相同数值保持原顺序。</p>
          </div>
        </t-form-item>
        <t-form-item label="角色" required-mark>
          <t-input v-model="projectForm.role" />
        </t-form-item>
        <t-form-item label="周期" required-mark>
          <t-input v-model="projectForm.period" placeholder="如 2024.01 - 2024.06" />
        </t-form-item>
        <t-form-item label="公司">
          <t-input v-model="projectForm.company" />
        </t-form-item>
        <t-form-item label="分类" required-mark>
          <t-select v-model="projectForm.category" :options="projectCategoryOptions" />
        </t-form-item>
        <t-form-item label="项目简介" required-mark>
          <t-textarea v-model="projectForm.description" :autosize="{ minRows: 3, maxRows: 5 }" />
        </t-form-item>
        <t-form-item label="技术">
          <t-textarea v-model="projectForm.technologiesText" :autosize="{ minRows: 2, maxRows: 4 }" placeholder="每行一项" />
        </t-form-item>
        <t-form-item label="职责">
          <t-textarea v-model="projectForm.responsibilitiesText" :autosize="{ minRows: 3, maxRows: 5 }" placeholder="每行一项" />
        </t-form-item>
        <t-form-item label="成果">
          <t-textarea v-model="projectForm.achievementsText" :autosize="{ minRows: 3, maxRows: 5 }" placeholder="每行一项" />
        </t-form-item>
      </t-form>
    </t-dialog>

    <t-dialog
      :visible="systemLinkDialogVisible"
      :header="editingSystemLinkId === null ? '新增系统入口' : '编辑系统入口'"
      :width="620"
      cancel-btn="取消"
      confirm-btn="确定"
      :on-cancel="closeSystemLinkDialog"
      :on-close="closeSystemLinkDialog"
      :on-confirm="submitSystemLink"
    >
      <t-form :data="systemLinkForm" label-align="right">
        <t-form-item label="链接名称" required-mark>
          <t-input v-model="systemLinkForm.name" placeholder="如 ToolsConsole" />
        </t-form-item>
        <t-form-item label="链接地址" required-mark>
          <t-input v-model="systemLinkForm.href" placeholder="如 /ToolsConsole 或 https://example.com" />
        </t-form-item>
      </t-form>
    </t-dialog>
  </div>
</template>

<script setup lang="ts">
import { computed, onMounted, reactive, ref } from 'vue';
import { MessagePlugin } from 'tdesign-vue-next';
import type { UploadFile, RequestMethodResponse } from 'tdesign-vue-next';
import { getByKeyApi, saveByKeyApi } from '@/api/system-config';
import http from '@/api/http';
import type { SiteProjectItem, SiteSystemLinkItem, SiteTechStackItem } from '@/types';

const TECH_STACK_KEY = 'SiteConfig:TechStack';
const PROJECTS_KEY = 'SiteConfig:Projects';
const SYSTEM_LINKS_KEY = 'SiteConfig:SystemLinks';

type ActiveTab = 'techStack' | 'projects' | 'systemLinks' | 'avatar' | 'resume';
const resumeProfile = reactive({ name: '', title: '', email: '', phone: '', location: '', summary: '' });
const resumeFields: { key: 'name' | 'title' | 'email' | 'phone' | 'location'; label: string }[] = [
  { key: 'name', label: '姓名' }, { key: 'title', label: '职业方向' },
  { key: 'email', label: '邮箱' }, { key: 'phone', label: '电话' }, { key: 'location', label: '所在地' },
];

const activeTab = ref<ActiveTab>('techStack');
const loading = ref(false);
const saving = ref(false);
const avatarUrl = ref('');
const uploadingAvatar = ref(false);
const avatarFiles = ref<UploadFile[]>([]);

function validateAvatar(item: UploadFile): boolean {
  const file = item.raw;
  if (!file) return false;
  if (!['image/jpeg', 'image/png', 'image/webp'].includes(file.type) || file.size > 2 * 1024 * 1024) {
    MessagePlugin.warning('请选择不超过 2MB 的 JPG、PNG 或 WebP 图片');
    return false;
  }
  return true;
}

async function uploadAvatar(files: UploadFile | UploadFile[]): Promise<RequestMethodResponse> {
  const file = (Array.isArray(files) ? files[0] : files)?.raw;
  if (!file) return { status: 'fail', error: '请选择图片', response: {} };
  uploadingAvatar.value = true;
  try {
    const data = new FormData();
    data.append('file', file);
    const response = await http.post('/SiteConfig/UploadAvatar', data, {
      headers: { 'Content-Type': 'multipart/form-data' },
    });
    avatarUrl.value = response.data.data.url;
    MessagePlugin.success('头像已上传并保存');
    return { status: 'success', response: { url: avatarUrl.value } };
  } catch (error) {
    const message = (error as Error).message || '头像上传失败';
    MessagePlugin.error(message);
    return { status: 'fail', error: message, response: {} };
  } finally {
    uploadingAvatar.value = false;
  }
}
const techStack = ref<SiteTechStackItem[]>([]);
const projects = ref<SiteProjectItem[]>([]);
const systemLinks = ref<SiteSystemLinkItem[]>([]);

const techColumns = [
  { colKey: 'name', title: '名称', width: 220, ellipsis: true },
  { colKey: 'category', title: '分类', width: 100 },
  { colKey: 'icon', title: '图标', width: 80 },
  { colKey: 'description', title: '描述', width: 320, ellipsis: true },
  { colKey: 'tags', title: '标签', width: 240 },
  { colKey: 'operation', title: '操作', width: 140, fixed: 'right' },
];

const projectColumns = [
  { colKey: 'sortOrder', title: '排序', width: 90, cell: (_h: unknown, { row }: { row: SiteProjectItem }) => row.sortOrder ?? 0 },
  { colKey: 'name', title: '项目名称', width: 180, ellipsis: true },
  { colKey: 'role', title: '角色', width: 140, ellipsis: true },
  { colKey: 'period', title: '周期', width: 150 },
  { colKey: 'company', title: '公司', width: 140, ellipsis: true },
  { colKey: 'category', title: '分类', width: 100 },
  { colKey: 'technologies', title: '技术', width: 260 },
  { colKey: 'operation', title: '操作', width: 140, fixed: 'right' },
];

const systemLinkColumns = [
  { colKey: 'name', title: '链接名称', width: 220, ellipsis: true },
  { colKey: 'href', title: '链接地址', width: 360, ellipsis: true },
  { colKey: 'operation', title: '操作', width: 140, fixed: 'right' },
];

const techCategoryOptions = [
  { label: '前端', value: 'frontend' },
  { label: '后端', value: 'backend' },
  { label: '其他', value: 'other' },
];

const projectCategoryOptions = [
  { label: '企业应用', value: 'enterprise' },
  { label: '移动端', value: 'mobile' },
  { label: '数据可视化', value: 'visualization' },
  { label: '安全相关', value: 'security' },
];

async function loadJsonConfig<T>(configKey: string): Promise<T[]> {
  try {
    const item = await getByKeyApi(configKey);
    const parsed = JSON.parse(item.configValue) as T[];
    return Array.isArray(parsed) ? parsed : [];
  } catch {
    return [];
  }
}

async function loadAll() {
  loading.value = true;
  try {
    try {
      const item = await getByKeyApi('SiteConfig:ResumeProfile');
      const profile = JSON.parse(item.configValue);
      for (const key of Object.keys(resumeProfile) as (keyof typeof resumeProfile)[]) {
        resumeProfile[key] = typeof profile?.[key] === 'string' ? profile[key] : '';
      }
    } catch {
      // 尚未设置时保留空表单。
    }
    try {
      avatarUrl.value = (await getByKeyApi('SiteConfig:AvatarUrl')).configValue;
    } catch {
      // 首次配置时该 Key 尚不存在，保留当前预览。
    }
    const [loadedTechStack, loadedProjects, loadedSystemLinks] = await Promise.all([
      loadJsonConfig<SiteTechStackItem>(TECH_STACK_KEY),
      loadJsonConfig<SiteProjectItem>(PROJECTS_KEY),
      loadJsonConfig<SiteSystemLinkItem>(SYSTEM_LINKS_KEY),
    ]);
    techStack.value = loadedTechStack;
    projects.value = loadedProjects;
    systemLinks.value = loadedSystemLinks;
  } finally {
    loading.value = false;
  }
}

async function saveActiveItems() {
  if (activeTab.value === 'avatar') return;
  saving.value = true;
  try {
    if (activeTab.value === 'resume') {
      await saveByKeyApi({
        configKey: 'SiteConfig:ResumeProfile',
        configValue: JSON.stringify(resumeProfile),
        remark: '公开简历个人基础信息',
      });
    } else if (activeTab.value === 'techStack') {
      await saveByKeyApi({
        configKey: TECH_STACK_KEY,
        configValue: JSON.stringify(techStack.value, null, 2),
        remark: 'ToolsConsoleIndex 技术栈配置',
      });
    } else if (activeTab.value === 'projects') {
      await saveByKeyApi({
        configKey: PROJECTS_KEY,
        configValue: JSON.stringify(projects.value, null, 2),
        remark: 'ToolsConsoleIndex 项目经历配置',
      });
    } else {
      await saveByKeyApi({
        configKey: SYSTEM_LINKS_KEY,
        configValue: JSON.stringify(systemLinks.value, null, 2),
        remark: 'ToolsConsoleIndex 系统入口配置',
      });
    }
    MessagePlugin.success('保存成功');
  } catch (error) {
    MessagePlugin.error((error as Error).message || '保存失败');
  } finally {
    saving.value = false;
  }
}

function splitLines(value: string): string[] {
  return value
    .split(/\r?\n/)
    .map((item) => item.trim())
    .filter(Boolean);
}

function nextId<T extends { id: number }>(items: T[]): number {
  return items.length === 0 ? 1 : Math.max(...items.map((item) => item.id)) + 1;
}

const techDialogVisible = ref(false);
const editingTechId = ref<number | null>(null);
const techForm = reactive({
  name: '',
  category: 'frontend',
  icon: '',
  description: '',
  tagsText: '',
});

const emptyTechForm = () => ({
  name: '',
  category: 'frontend',
  icon: '',
  description: '',
  tagsText: '',
});

function openCreateTech() {
  editingTechId.value = null;
  Object.assign(techForm, emptyTechForm());
  techDialogVisible.value = true;
}

function openEditTech(row: SiteTechStackItem) {
  editingTechId.value = row.id;
  Object.assign(techForm, {
    name: row.name,
    category: row.category,
    icon: row.icon,
    description: row.description,
    tagsText: row.tags.join('\n'),
  });
  techDialogVisible.value = true;
}

function closeTechDialog() {
  techDialogVisible.value = false;
}

function submitTech() {
  if (!techForm.name.trim() || !techForm.description.trim()) {
    MessagePlugin.warning('名称和描述不能为空');
    return;
  }

  const item: SiteTechStackItem = {
    id: editingTechId.value ?? nextId(techStack.value),
    name: techForm.name.trim(),
    category: techForm.category,
    icon: techForm.icon.trim() || '•',
    description: techForm.description.trim(),
    tags: splitLines(techForm.tagsText),
  };

  if (editingTechId.value === null) {
    techStack.value = [...techStack.value, item];
  } else {
    techStack.value = techStack.value.map((tech) => (tech.id === item.id ? item : tech));
  }
  techDialogVisible.value = false;
}

function removeTech(id: number) {
  techStack.value = techStack.value.filter((item) => item.id !== id);
}

const projectDialogVisible = ref(false);
const editingProjectId = ref<number | null>(null);
const projectForm = reactive({
  sortOrder: 0,
  name: '',
  role: '',
  period: '',
  company: '',
  category: 'enterprise',
  description: '',
  technologiesText: '',
  responsibilitiesText: '',
  achievementsText: '',
});

const emptyProjectForm = () => ({
  sortOrder: 0,
  name: '',
  role: '',
  period: '',
  company: '',
  category: 'enterprise',
  description: '',
  technologiesText: '',
  responsibilitiesText: '',
  achievementsText: '',
});

function openCreateProject() {
  editingProjectId.value = null;
  Object.assign(projectForm, emptyProjectForm());
  projectDialogVisible.value = true;
}

function openEditProject(row: SiteProjectItem) {
  editingProjectId.value = row.id;
  Object.assign(projectForm, {
    sortOrder: row.sortOrder ?? 0,
    name: row.name,
    role: row.role,
    period: row.period,
    company: row.company,
    category: row.category,
    description: row.description,
    technologiesText: row.technologies.join('\n'),
    responsibilitiesText: row.responsibilities.join('\n'),
    achievementsText: row.achievements.join('\n'),
  });
  projectDialogVisible.value = true;
}

function closeProjectDialog() {
  projectDialogVisible.value = false;
}

function submitProject() {
  if (!Number.isSafeInteger(projectForm.sortOrder)) {
    MessagePlugin.warning('排序必须为整数');
    return;
  }
  if (!projectForm.name.trim() || !projectForm.role.trim() || !projectForm.period.trim() || !projectForm.description.trim()) {
    MessagePlugin.warning('项目名称、角色、周期和简介不能为空');
    return;
  }

  const item: SiteProjectItem = {
    sortOrder: projectForm.sortOrder,
    id: editingProjectId.value ?? nextId(projects.value),
    name: projectForm.name.trim(),
    role: projectForm.role.trim(),
    period: projectForm.period.trim(),
    company: projectForm.company.trim(),
    category: projectForm.category,
    description: projectForm.description.trim(),
    technologies: splitLines(projectForm.technologiesText),
    responsibilities: splitLines(projectForm.responsibilitiesText),
    achievements: splitLines(projectForm.achievementsText),
  };

  if (editingProjectId.value === null) {
    projects.value = [...projects.value, item];
  } else {
    projects.value = projects.value.map((project) => (project.id === item.id ? item : project));
  }
  projectDialogVisible.value = false;
}

function removeProject(id: number) {
  projects.value = projects.value.filter((item) => item.id !== id);
}

const systemLinkDialogVisible = ref(false);
const editingSystemLinkId = ref<number | null>(null);
const systemLinkForm = reactive({
  name: '',
  href: '',
});

const emptySystemLinkForm = () => ({
  name: '',
  href: '',
});

function openCreateSystemLink() {
  editingSystemLinkId.value = null;
  Object.assign(systemLinkForm, emptySystemLinkForm());
  systemLinkDialogVisible.value = true;
}

function openEditSystemLink(row: SiteSystemLinkItem) {
  editingSystemLinkId.value = row.id;
  Object.assign(systemLinkForm, {
    name: row.name,
    href: row.href,
  });
  systemLinkDialogVisible.value = true;
}

function closeSystemLinkDialog() {
  systemLinkDialogVisible.value = false;
}

function submitSystemLink() {
  if (!systemLinkForm.name.trim() || !systemLinkForm.href.trim()) {
    MessagePlugin.warning('链接名称和链接地址不能为空');
    return;
  }

  const item: SiteSystemLinkItem = {
    id: editingSystemLinkId.value ?? nextId(systemLinks.value),
    name: systemLinkForm.name.trim(),
    href: systemLinkForm.href.trim(),
  };

  if (editingSystemLinkId.value === null) {
    systemLinks.value = [...systemLinks.value, item];
  } else {
    systemLinks.value = systemLinks.value.map((link) => (link.id === item.id ? item : link));
  }
  systemLinkDialogVisible.value = false;
}

function removeSystemLink(id: number) {
  systemLinks.value = systemLinks.value.filter((item) => item.id !== id);
}

const activeCountText = computed(() => {
  if (activeTab.value === 'techStack') {
    return `${techStack.value.length} 项技术栈`;
  }
  if (activeTab.value === 'projects') {
    return `${projects.value.length} 个项目`;
  }
  return `${systemLinks.value.length} 个入口`;
});

onMounted(loadAll);
</script>

<style scoped>
.resume-form { max-width: 760px; padding: 24px 0; }
.avatar-config {
  padding: 20px 0;
}
.avatar-config p { color: #6b7280; font-size: 13px; }
.avatar-preview { display: block; width: 100px; height: 100px; object-fit: cover; border-radius: 50%; margin-bottom: 12px; }
.site-config-page {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.toolbar-card :deep(.t-card__body),
.list-card :deep(.t-card__body) {
  padding: 16px;
}

.toolbar {
  display: flex;
  align-items: center;
  gap: 12px;
}

.page-heading {
  font-size: 16px;
  font-weight: 700;
  color: #1f2937;
}

.page-subtitle {
  margin-top: 4px;
  color: #6b7280;
  font-size: 13px;
}

.spacer {
  flex: 1;
}

.tab-actions {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin: 8px 0 12px;
}

.count-text {
  color: #6b7280;
  font-size: 13px;
}

.tag-item {
  margin: 0 6px 6px 0;
}
</style>
