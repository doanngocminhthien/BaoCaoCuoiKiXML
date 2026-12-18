<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes" />
  <xsl:decimal-format name="vn" grouping-separator="." decimal-separator="," />

  <xsl:param name="maHD" />
  <xsl:param name="dataDir" />

  <xsl:variable name="nhanViens" select="document(concat($dataDir, 'NhanVien.xml'))/NhanViens/NhanVien" />
  <xsl:variable name="sanPhams" select="document(concat($dataDir, 'SanPham.xml'))/SanPhams/SanPham" />

  <xsl:template match="/">
    <xsl:variable name="hd" select="/HoaDons/HoaDon[MaHD = $maHD]" />
    <html lang="vi">
      <head>
        <meta charset="utf-8" />
        <title>Hóa đơn <xsl:value-of select="$hd/MaHD" /></title>
        <style>
          body { font-family: Arial, sans-serif; margin: 32px; color: #222; }
          .box { max-width: 760px; margin: 0 auto; }
          h1, h2 { text-align: center; margin: 4px 0; }
          .info { margin: 18px 0; line-height: 1.7; }
          table { width: 100%; border-collapse: collapse; margin-top: 12px; }
          th, td { border: 1px solid #999; padding: 8px 10px; }
          th { background: #f2f2f2; }
          .num { text-align: right; }
          .center { text-align: center; }
          .total { margin-top: 16px; text-align: right; font-size: 18px; font-weight: bold; }
        </style>
      </head>
      <body>
        <div class="box">
          <h1>CỬA HÀNG GIÀY</h1>
          <h2>HÓA ĐƠN BÁN HÀNG</h2>
          <div class="info">
            <div><strong>Mã hóa đơn:</strong>&#160;<xsl:value-of select="$hd/MaHD" /></div>
            <div><strong>Ngày lập:</strong>&#160;<xsl:value-of select="concat(substring($hd/NgayLap, 9, 2), '/', substring($hd/NgayLap, 6, 2), '/', substring($hd/NgayLap, 1, 4))" /></div>
            <div>
              <strong>Nhân viên:</strong>&#160;
              <xsl:variable name="maNV" select="$hd/MaNV" />
              <xsl:value-of select="$nhanViens[MaNV = $maNV]/HoTen" />
              (<xsl:value-of select="$maNV" />)
            </div>
            <div><strong>Khách hàng:</strong>&#160;<xsl:value-of select="$hd/TenKhachHang" /></div>
          </div>

          <table>
            <thead>
              <tr>
                <th class="center">STT</th>
                <th>Tên sản phẩm</th>
                <th class="num">Số lượng</th>
                <th class="num">Đơn giá</th>
                <th class="num">Thành tiền</th>
              </tr>
            </thead>
            <tbody>
              <xsl:for-each select="$hd/ChiTietHoaDon/ChiTiet">
                <xsl:variable name="maSP" select="MaSP" />
                <tr>
                  <td class="center"><xsl:value-of select="position()" /></td>
                  <td><xsl:value-of select="$sanPhams[MaSP = $maSP]/TenSP" /></td>
                  <td class="num"><xsl:value-of select="SoLuong" /></td>
                  <td class="num"><xsl:value-of select="format-number(DonGia, '#.##0', 'vn')" /></td>
                  <td class="num"><xsl:value-of select="format-number(SoLuong * DonGia, '#.##0', 'vn')" /></td>
                </tr>
              </xsl:for-each>
            </tbody>
          </table>

          <div class="total">
            Tổng tiền: <xsl:value-of select="format-number($hd/TongTien, '#.##0', 'vn')" /> đ
          </div>
        </div>
      </body>
    </html>
  </xsl:template>
</xsl:stylesheet>
