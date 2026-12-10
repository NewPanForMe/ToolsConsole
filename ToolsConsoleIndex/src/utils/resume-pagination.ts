/** 在导出宽度下按实际行拆分正文，供 html2pdf 在完整行之间分页。 */
export function prepareResumePagination(root: HTMLElement): void {
  for (const paragraph of root.querySelectorAll<HTMLElement>('p, li')) {
    const walker = document.createTreeWalker(paragraph, NodeFilter.SHOW_TEXT)
    const lines: Range[] = []
    let top: number | undefined
    let node: Node | null
    while ((node = walker.nextNode())) {
      const text = node.textContent ?? ''
      // 按 Unicode 字符迭代，避免切开 emoji 的代理对。
      let offset = 0
      for (const character of text) {
        const range = document.createRange()
        range.setStart(node, offset)
        offset += character.length
        range.setEnd(node, offset)
        const rect = range.getBoundingClientRect()
        if (rect.height === 0) continue
        if (top === undefined || Math.abs(rect.top - top) > 2) {
          lines.push(range)
          top = rect.top
        } else {
          lines[lines.length - 1]!.setEnd(node, offset)
        }
      }
    }
    if (lines.length < 2) continue
    const fragments = lines.map((range) => range.cloneContents())
    paragraph.replaceChildren(...fragments.map((fragment) => {
      const line = document.createElement('span')
      line.className = 'resume-line'
      line.style.cssText = 'display:block;break-inside:avoid;page-break-inside:avoid;white-space:pre;'
      line.append(fragment)
      return line
    }))
  }
}
