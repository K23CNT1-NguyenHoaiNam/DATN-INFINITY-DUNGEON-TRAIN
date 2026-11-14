const fs = require('fs');
const path = require('path');

function generateUC01Drawio() {
  return `<?xml version="1.0" encoding="UTF-8"?>
<mxfile host="app.diagrams.net" modified="${new Date().toISOString()}" agent="Antigravity" version="21.0.0" type="device">
  <diagram id="uc01-diagram" name="Đặc tả Use Case UC_01">
    <mxGraphModel dx="1400" dy="900" grid="1" gridSize="10" guides="1" tooltips="1" connect="1" arrows="1" fold="1" page="1" pageScale="1" pageWidth="1400" pageHeight="900" math="0" shadow="0">
      <root>
        <mxCell id="0" />
        <mxCell id="1" parent="0" />

        <!-- System Boundary Box -->
        <mxCell id="sys_box" value="Phân hệ Tác chiến &amp; Kỹ năng Vũ khí (Combat Subsystem)" style="swimlane;whiteSpace=wrap;html=1;startSize=32;horizontal=1;containerType=tree;fillColor=#F0F9FF;strokeColor=#0284C7;strokeWidth=2;fontSize=14;fontStyle=1;fontColor=#0369A1;align=center;" vertex="1" parent="1">
          <mxGeometry x="240" y="50" width="880" height="720" as="geometry" />
        </mxCell>

        <!-- ACTOR: Người chơi (Left) -->
        <mxCell id="act_player" value="Người chơi&#xa;(Player)" style="shape=umlActor;verticalLabelPosition=bottom;verticalAlign=top;html=1;outlineConnect=0;fillColor=#E0E7FF;strokeColor=#4338CA;strokeWidth=2;fontSize=13;fontStyle=1;fontColor=#312E81;" vertex="1" parent="1">
          <mxGeometry x="70" y="340" width="60" height="100" as="geometry" />
        </mxCell>

        <!-- ACTOR: Kẻ địch (Right) -->
        <mxCell id="act_enemy" value="Kẻ địch&#xa;(Enemy AI)" style="shape=umlActor;verticalLabelPosition=bottom;verticalAlign=top;html=1;outlineConnect=0;fillColor=#FEE2E2;strokeColor=#DC2626;strokeWidth=2;fontSize=13;fontStyle=1;fontColor=#991B1B;" vertex="1" parent="1">
          <mxGeometry x="1220" y="340" width="60" height="100" as="geometry" />
        </mxCell>

        <!-- MAIN USE CASE: UC_01 -->
        <mxCell id="uc_main" value="&lt;b&gt;UC_01: Tác chiến &amp;amp; Thi triển kỹ năng vũ khí&lt;/b&gt;&lt;hr style=&quot;margin:3px 0;border-top:1px dashed #0284C7;&quot;/&gt;&lt;small&gt;&lt;i&gt;extension points:&lt;/i&gt;&lt;br/&gt;Không đủ Mana / Đang hồi chiêu&lt;br/&gt;Máu nguy cấp (&amp;le; 25%)&lt;/small&gt;" style="ellipse;whiteSpace=wrap;html=1;fillColor=#BAE6FD;strokeColor=#0284C7;strokeWidth=2.2;fontSize=12;fontColor=#0F172A;align=center;" vertex="1" parent="sys_box">
          <mxGeometry x="50" y="270" width="260" height="110" as="geometry" />
        </mxCell>

        <!-- SUB UC 1: Ngắm bắn 360 độ -->
        <mxCell id="uc_aim" value="Ngắm bắn 360 độ&#xa;theo con trỏ chuột" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=1.6;fontSize=11;fontColor=#0F172A;" vertex="1" parent="sys_box">
          <mxGeometry x="400" y="70" width="180" height="55" as="geometry" />
        </mxCell>

        <!-- SUB UC 2: Tấn công cơ bản (Bắn đạn / Chém cận chiến) -->
        <mxCell id="uc_basic_atk" value="Tấn công cơ bản&#xa;(Chuột trái: Đạn / Chém)" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=1.6;fontSize=11;fontColor=#0F172A;" vertex="1" parent="sys_box">
          <mxGeometry x="400" y="160" width="180" height="55" as="geometry" />
        </mxCell>

        <!-- SUB UC 3: Khởi tạo đạn đạo từ Object Pool -->
        <mxCell id="uc_pool" value="Khởi tạo đạn đạo &amp; hiệu ứng&#xa;từ kho Object Pool" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=1.5;fontSize=11;fontColor=#0F172A;" vertex="1" parent="sys_box">
          <mxGeometry x="660" y="160" width="180" height="55" as="geometry" />
        </mxCell>

        <!-- SUB UC 4: Kích hoạt kỹ năng đặc biệt của vũ khí -->
        <mxCell id="uc_skill" value="Kích hoạt kỹ năng vũ khí&#xa;(Chuột phải / Phím Q)" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=1.6;fontSize=11;fontColor=#0F172A;" vertex="1" parent="sys_box">
          <mxGeometry x="400" y="270" width="180" height="55" as="geometry" />
        </mxCell>

        <!-- EXTEND UC 1: Xử lý hết Mana / Chờ Cooldown -->
        <mxCell id="uc_ext_mana" value="Xử lý cảnh báo hết Mana&#xa;&amp; Chờ hồi chiêu (Cooldown)" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FEF2F2;strokeColor=#DC2626;strokeWidth=1.6;fontSize=11;fontColor=#991B1B;" vertex="1" parent="sys_box">
          <mxGeometry x="400" y="370" width="190" height="60" as="geometry" />
        </mxCell>

        <!-- EXTEND UC 2: Sử dụng dược phẩm hồi phục khẩn cấp -->
        <mxCell id="uc_ext_pot" value="Sử dụng bình Máu / Mana&#xa;hồi phục khẩn cấp" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FEF3C7;strokeColor=#D97706;strokeWidth=1.6;fontSize=11;fontColor=#92400E;" vertex="1" parent="sys_box">
          <mxGeometry x="400" y="470" width="190" height="60" as="geometry" />
        </mxCell>

        <!-- SUB UC 5: Áp dụng sát thương & Hiệu ứng va chạm -->
        <mxCell id="uc_damage" value="Áp dụng sát thương, trừ HP quái&#xa;&amp; Hiển thị số nhảy nổi (Floating Text)" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=1.6;fontSize=11;fontColor=#0F172A;" vertex="1" parent="sys_box">
          <mxGeometry x="400" y="580" width="220" height="65" as="geometry" />
        </mxCell>

        <!-- ================= ASSOCIATIONS ================= -->
        <mxCell id="assoc_p" style="endArrow=none;html=1;strokeColor=#4338CA;strokeWidth=2;" edge="1" parent="1" source="act_player" target="uc_main">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>
        <mxCell id="assoc_e" style="endArrow=none;html=1;strokeColor=#DC2626;strokeWidth=2;" edge="1" parent="1" source="act_enemy" target="uc_damage">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- ================= INCLUDES & EXTENDS ================= -->
        <!-- uc_main <<include>> uc_aim -->
        <mxCell id="inc_aim" value="&amp;lt;&amp;lt;include&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#0284C7;strokeWidth=1.6;endFill=0;fontSize=10.5;fontColor=#0369A1;" edge="1" parent="sys_box" source="uc_main" target="uc_aim">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- uc_main <<include>> uc_basic_atk -->
        <mxCell id="inc_basic" value="&amp;lt;&amp;lt;include&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#0284C7;strokeWidth=1.6;endFill=0;fontSize=10.5;fontColor=#0369A1;" edge="1" parent="sys_box" source="uc_main" target="uc_basic_atk">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- uc_basic_atk <<include>> uc_pool -->
        <mxCell id="inc_pool" value="&amp;lt;&amp;lt;include&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#0284C7;strokeWidth=1.6;endFill=0;fontSize=10.5;fontColor=#0369A1;" edge="1" parent="sys_box" source="uc_basic_atk" target="uc_pool">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- uc_main <<include>> uc_skill -->
        <mxCell id="inc_skill" value="&amp;lt;&amp;lt;include&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#0284C7;strokeWidth=1.6;endFill=0;fontSize=10.5;fontColor=#0369A1;" edge="1" parent="sys_box" source="uc_main" target="uc_skill">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- uc_ext_mana <<extend>> uc_main -->
        <mxCell id="ext_mana" value="&amp;lt;&amp;lt;extend&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#DC2626;strokeWidth=1.6;endFill=0;fontSize=10.5;fontColor=#991B1B;" edge="1" parent="sys_box" source="uc_ext_mana" target="uc_main">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- uc_ext_pot <<extend>> uc_main -->
        <mxCell id="ext_pot" value="&amp;lt;&amp;lt;extend&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#D97706;strokeWidth=1.6;endFill=0;fontSize=10.5;fontColor=#92400E;" edge="1" parent="sys_box" source="uc_ext_pot" target="uc_main">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- uc_main <<include>> uc_damage -->
        <mxCell id="inc_damage" value="&amp;lt;&amp;lt;include&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#0284C7;strokeWidth=1.6;endFill=0;fontSize=10.5;fontColor=#0369A1;" edge="1" parent="sys_box" source="uc_main" target="uc_damage">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

      </root>
    </mxGraphModel>
  </diagram>
</mxfile>`;
}

function generateUC01SVG() {
  return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1420 860" width="100%" height="100%" style="background-color: #ffffff; font-family: 'Segoe UI', Arial, sans-serif;">
  <defs>
    <marker id="arr-blue" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">
      <path d="M 0 1 L 9 5 L 0 9" fill="none" stroke="#0284C7" stroke-width="1.8"/>
    </marker>
    <marker id="arr-red" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">
      <path d="M 0 1 L 9 5 L 0 9" fill="none" stroke="#DC2626" stroke-width="1.8"/>
    </marker>
    <marker id="arr-amber" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">
      <path d="M 0 1 L 9 5 L 0 9" fill="none" stroke="#D97706" stroke-width="1.8"/>
    </marker>
    <filter id="shadow" x="-5%" y="-5%" width="110%" height="110%">
      <feDropShadow dx="2" dy="3" stdDeviation="3" flood-opacity="0.12"/>
    </filter>
  </defs>

  <!-- Title Top -->
  <text x="710" y="32" font-size="20" font-weight="bold" fill="#0F172A" text-anchor="middle">SƠ ĐỒ PHÂN RÃ USE CASE UC_01: TÁC CHIẾN VÀ THI TRIỂN KỸ NĂNG VŨ KHÍ</text>

  <!-- System Boundary -->
  <rect x="230" y="55" width="940" height="740" rx="8" fill="#F0F9FF" stroke="#0284C7" stroke-width="2.5" filter="url(#shadow)"/>
  <rect x="230" y="55" width="940" height="36" rx="8" fill="#BAE6FD" stroke="#0284C7" stroke-width="1"/>
  <text x="700" y="80" font-size="16" font-weight="bold" fill="#0369A1" text-anchor="middle">Phân hệ Tác chiến &amp; Kỹ năng Vũ khí (Combat Subsystem)</text>

  <!-- ================= ACTORS ================= -->
  <!-- Player (Left) -->
  <g transform="translate(60, 360)">
    <circle cx="45" cy="22" r="16" fill="#E0E7FF" stroke="#4338CA" stroke-width="2.5"/>
    <line x1="45" y1="38" x2="45" y2="78" stroke="#4338CA" stroke-width="2.5"/>
    <line x1="15" y1="52" x2="75" y2="52" stroke="#4338CA" stroke-width="2.5"/>
    <line x1="45" y1="78" x2="25" y2="115" stroke="#4338CA" stroke-width="2.5"/>
    <line x1="45" y1="78" x2="65" y2="115" stroke="#4338CA" stroke-width="2.5"/>
    <text x="45" y="140" font-size="14" font-weight="bold" fill="#312E81" text-anchor="middle">Người chơi</text>
    <text x="45" y="158" font-size="12" fill="#4338CA" text-anchor="middle">(Player)</text>
  </g>

  <!-- Enemy AI (Right) -->
  <g transform="translate(1260, 360)">
    <circle cx="45" cy="22" r="16" fill="#FEE2E2" stroke="#DC2626" stroke-width="2.5"/>
    <line x1="45" y1="38" x2="45" y2="78" stroke="#DC2626" stroke-width="2.5"/>
    <line x1="15" y1="52" x2="75" y2="52" stroke="#DC2626" stroke-width="2.5"/>
    <line x1="45" y1="78" x2="25" y2="115" stroke="#DC2626" stroke-width="2.5"/>
    <line x1="45" y1="78" x2="65" y2="115" stroke="#DC2626" stroke-width="2.5"/>
    <text x="45" y="140" font-size="14" font-weight="bold" fill="#991B1B" text-anchor="middle">Kẻ địch</text>
    <text x="45" y="158" font-size="12" fill="#DC2626" text-anchor="middle">(Enemy AI)</text>
  </g>

  <!-- ================= USE CASES ================= -->
  <!-- MAIN UC: UC_01 (With Extension Points) -->
  <g filter="url(#shadow)">
    <ellipse cx="400" cy="400" rx="145" ry="58" fill="#BAE6FD" stroke="#0284C7" stroke-width="2.5"/>
    <text x="400" y="378" font-size="13" font-weight="bold" fill="#0F172A" text-anchor="middle">UC_01: Tác chiến &amp; Thi triển</text>
    <text x="400" y="396" font-size="13" font-weight="bold" fill="#0F172A" text-anchor="middle">kỹ năng vũ khí</text>
    <line x1="285" y1="406" x2="515" y2="406" stroke="#0284C7" stroke-width="1.2" stroke-dasharray="3,2"/>
    <text x="400" y="421" font-size="10.5" font-style="italic" fill="#475569" text-anchor="middle">extension points:</text>
    <text x="400" y="436" font-size="10.5" fill="#0369A1" text-anchor="middle">Thiếu Mana / Cooldown; Máu &le; 25%</text>
  </g>

  <!-- Sub UC: Aim 360 -->
  <g filter="url(#shadow)">
    <ellipse cx="760" cy="140" rx="110" ry="28" fill="#FFFFFF" stroke="#0284C7" stroke-width="1.8"/>
    <text x="760" y="137" font-size="12" fill="#0F172A" text-anchor="middle">Ngắm bắn 360 độ</text>
    <text x="760" y="153" font-size="12" fill="#0F172A" text-anchor="middle">theo con trỏ chuột</text>
  </g>

  <!-- Sub UC: Basic Attack -->
  <g filter="url(#shadow)">
    <ellipse cx="760" cy="235" rx="115" ry="28" fill="#FFFFFF" stroke="#0284C7" stroke-width="1.8"/>
    <text x="760" y="232" font-size="12" fill="#0F172A" text-anchor="middle">Tấn công cơ bản</text>
    <text x="760" y="248" font-size="12" fill="#0F172A" text-anchor="middle">(Chuột trái: Bắn đạn / Chém)</text>
  </g>

  <!-- Sub UC: Object Pool -->
  <g filter="url(#shadow)">
    <ellipse cx="1040" cy="235" rx="100" ry="28" fill="#FFFFFF" stroke="#0284C7" stroke-width="1.6"/>
    <text x="1040" y="232" font-size="11" fill="#0F172A" text-anchor="middle">Khởi tạo đạn &amp; hiệu ứng</text>
    <text x="1040" y="248" font-size="11" fill="#0F172A" text-anchor="middle">từ kho Object Pool</text>
  </g>

  <!-- Sub UC: Weapon Skill -->
  <g filter="url(#shadow)">
    <ellipse cx="760" cy="335" rx="115" ry="28" fill="#FFFFFF" stroke="#0284C7" stroke-width="1.8"/>
    <text x="760" y="332" font-size="12" fill="#0F172A" text-anchor="middle">Kích hoạt kỹ năng đặc biệt</text>
    <text x="760" y="348" font-size="12" fill="#0F172A" text-anchor="middle">(Chuột phải / Phím Q)</text>
  </g>

  <!-- Extend UC: Out of Mana / Cooldown -->
  <g filter="url(#shadow)">
    <ellipse cx="760" cy="445" rx="125" ry="32" fill="#FEF2F2" stroke="#DC2626" stroke-width="1.8"/>
    <text x="760" y="441" font-size="11.5" font-weight="bold" fill="#991B1B" text-anchor="middle">Xử lý cảnh báo hết Mana &amp;</text>
    <text x="760" y="457" font-size="11.5" fill="#991B1B" text-anchor="middle">Chờ hồi chiêu (Cooldown)</text>
  </g>

  <!-- Extend UC: Emergency Potion -->
  <g filter="url(#shadow)">
    <ellipse cx="760" cy="555" rx="120" ry="30" fill="#FEF3C7" stroke="#D97706" stroke-width="1.8"/>
    <text x="760" y="551" font-size="11.5" font-weight="bold" fill="#92400E" text-anchor="middle">Sử dụng dược phẩm</text>
    <text x="760" y="567" font-size="11.5" fill="#92400E" text-anchor="middle">hồi phục khẩn cấp</text>
  </g>

  <!-- Sub UC: Hit Damage & Floating Text -->
  <g filter="url(#shadow)">
    <ellipse cx="760" cy="670" rx="135" ry="34" fill="#FFFFFF" stroke="#0284C7" stroke-width="2"/>
    <text x="760" y="665" font-size="12" font-weight="bold" fill="#0F172A" text-anchor="middle">Áp dụng sát thương &amp; trừ HP quái</text>
    <text x="760" y="682" font-size="11" fill="#0F172A" text-anchor="middle">(Hit Flash &amp; Floating Damage Text)</text>
  </g>

  <!-- ================= ASSOCIATIONS ================= -->
  <!-- Player -> Main UC -->
  <line x1="125" y1="410" x2="255" y2="400" stroke="#4338CA" stroke-width="2.2"/>

  <!-- Enemy AI -> Hit Damage -->
  <line x1="1260" y1="410" x2="895" y2="670" stroke="#DC2626" stroke-width="2.2"/>

  <!-- ================= INCLUDES & EXTENDS ================= -->
  <!-- uc_main -> uc_aim (include) -->
  <line x1="475" y1="350" x2="685" y2="165" stroke="#0284C7" stroke-width="1.8" stroke-dasharray="5,4" marker-end="url(#arr-blue)"/>
  <text x="560" y="235" font-size="11" font-weight="bold" fill="#0284C7">&lt;&lt;include&gt;&gt;</text>

  <!-- uc_main -> uc_basic_atk (include) -->
  <line x1="510" y1="365" x2="665" y2="260" stroke="#0284C7" stroke-width="1.8" stroke-dasharray="5,4" marker-end="url(#arr-blue)"/>
  <text x="595" y="300" font-size="11" font-weight="bold" fill="#0284C7">&lt;&lt;include&gt;&gt;</text>

  <!-- uc_basic_atk -> uc_pool (include) -->
  <line x1="875" y1="235" x2="940" y2="235" stroke="#0284C7" stroke-width="1.8" stroke-dasharray="5,4" marker-end="url(#arr-blue)"/>
  <text x="905" y="224" font-size="11" font-weight="bold" fill="#0284C7">&lt;&lt;include&gt;&gt;</text>

  <!-- uc_main -> uc_skill (include) -->
  <line x1="540" y1="385" x2="650" y2="350" stroke="#0284C7" stroke-width="1.8" stroke-dasharray="5,4" marker-end="url(#arr-blue)"/>
  <text x="605" y="380" font-size="11" font-weight="bold" fill="#0284C7">&lt;&lt;include&gt;&gt;</text>

  <!-- uc_ext_mana -> uc_main (extend) -->
  <line x1="635" y1="435" x2="540" y2="415" stroke="#DC2626" stroke-width="1.8" stroke-dasharray="5,4" marker-end="url(#arr-red)"/>
  <text x="595" y="445" font-size="11" font-weight="bold" fill="#DC2626">&lt;&lt;extend&gt;&gt;</text>

  <!-- uc_ext_pot -> uc_main (extend) -->
  <line x1="640" y1="540" x2="515" y2="445" stroke="#D97706" stroke-width="1.8" stroke-dasharray="5,4" marker-end="url(#arr-amber)"/>
  <text x="590" y="510" font-size="11" font-weight="bold" fill="#D97706">&lt;&lt;extend&gt;&gt;</text>

  <!-- uc_main -> uc_damage (include) -->
  <line x1="480" y1="450" x2="680" y2="640" stroke="#0284C7" stroke-width="1.8" stroke-dasharray="5,4" marker-end="url(#arr-blue)"/>
  <text x="555" y="570" font-size="11" font-weight="bold" fill="#0284C7">&lt;&lt;include&gt;&gt;</text>

  <!-- Caption Underneath -->
  <text x="700" y="830" font-size="15" font-style="italic" font-weight="bold" fill="#1E293B" text-anchor="middle">Hình 2.3. Sơ đồ phân rã Use Case UC_01: Tác chiến và Thi triển kỹ năng vũ khí</text>
</svg>`;
}

const docsDir = path.resolve(__dirname, '..', 'docs');
const drawioPath = path.join(docsDir, 'so_do_usecase_uc01.drawio');
const svgPath = path.join(docsDir, 'so_do_usecase_uc01.svg');

fs.writeFileSync(drawioPath, generateUC01Drawio(), 'utf8');
fs.writeFileSync(svgPath, generateUC01SVG(), 'utf8');

console.log('Generated UC_01 diagram files successfully!');
