<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" />
  <xsl:template match="/rss/channel">
    <html lang="vi">
      <head>
        <meta charset="utf-8" />
        <title><xsl:value-of select="title" /></title>
        <style>
          body { font-family: 'Segoe UI', sans-serif; max-width: 900px; margin: 32px auto; padding: 0 16px; background: #f5f7fa; color: #222; }
          header { background: #1e293b; color: #fff; padding: 20px 24px; border-radius: 8px; margin-bottom: 24px; }
          header h1 { margin: 0 0 6px; font-size: 22px; }
          header p { margin: 0; color: #cbd5e1; font-size: 14px; }
          .item { background: #fff; border: 1px solid #e2e8f0; border-radius: 8px; padding: 16px 20px; margin-bottom: 12px; }
          .item-top { display: flex; justify-content: space-between; align-items: baseline; gap: 12px; margin-bottom: 6px; }
          .item-title { font-size: 16px; font-weight: 600; color: #0f172a; }
          .item-cat { font-size: 12px; background: #e0f2fe; color: #0369a1; padding: 2px 10px; border-radius: 999px; white-space: nowrap; }
          .item-desc { font-size: 14px; color: #475569; }
        </style>
      </head>
      <body>
        <header>
          <h1><xsl:value-of select="title" /></h1>
          <p><xsl:value-of select="description" /></p>
        </header>
        <xsl:for-each select="item">
          <div class="item">
            <div class="item-top">
              <span class="item-title"><xsl:value-of select="title" /></span>
              <span class="item-cat"><xsl:value-of select="category" /></span>
            </div>
            <div class="item-desc"><xsl:value-of select="description" /></div>
          </div>
        </xsl:for-each>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
