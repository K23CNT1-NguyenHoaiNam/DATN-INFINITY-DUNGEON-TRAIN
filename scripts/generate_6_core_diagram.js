const fs = require('fs');
const path = require('path');

// Generate Draw.io XML for the 6 Core Use Cases
function generateDrawioXML() {
  return `<?xml version="1.0" encoding="UTF-8"?>
<mxfile host="app.diagrams.net" modified="${new Date().toISOString()}" agent="Antigravity" version="21.0.0" type="device">
  <diagram id="core-usecase-diagram" name="Sơ đồ 6 Use Case Cốt Lõi">
    <mxGraphModel dx="1600" dy="1000" grid="1" gridSize="10" guides="1" tooltips="1" connect="1" arrows="1" fold="1" page="1" pageScale="1" pageWidth="1600" pageHeight="1000" math="0" shadow="0">
      <root>
        <mxCell id="0" />
        <mxCell id="1" parent="0" />

        <!-- System Boundary Box -->
        <mxCell id="sys_box" value="Hệ thống Game Infinity Dungeon Train" style="swimlane;whiteSpace=wrap;html=1;startSize=32;horizontal=1;containerType=tree;fillColor=#F0F9FF;strokeColor=#0284C7;strokeWidth=2;fontSize=15;fontStyle=1;fontColor=#0369A1;align=center;" vertex="1" parent="1">
          <mxGeometry x="240" y="60" width="940" height="740" as="geometry" />
        </mxCell>

        <!-- ACTOR: Người chơi (Left) -->
        <mxCell id="act_player" value="Người chơi&#xa;(Player)" style="shape=umlActor;verticalLabelPosition=bottom;verticalAlign=top;html=1;outlineConnect=0;fillColor=#E0E7FF;strokeColor=#4338CA;strokeWidth=2;fontSize=13;fontStyle=1;fontColor=#312E81;" vertex="1" parent="1">
          <mxGeometry x="70" y="380" width="60" height="100" as="geometry" />
        </mxCell>

        <!-- ACTOR: Kẻ địch tổng quát (Right Center) -->
        <mxCell id="act_enemy" value="Kẻ địch (Enemy AI)" style="shape=umlActor;verticalLabelPosition=bottom;verticalAlign=top;html=1;outlineConnect=0;fillColor=#FEE2E2;strokeColor=#DC2626;strokeWidth=2;fontSize=13;fontStyle=1;fontColor=#991B1B;" vertex="1" parent="1">
          <mxGeometry x="1270" y="380" width="60" height="100" as="geometry" />
        </mxCell>

        <!-- ACTOR: Quái nhỏ (Right Top Child) -->
        <mxCell id="act_minion" value="Quái nhỏ&#xa;(Minion &amp; Elite)" style="shape=umlActor;verticalLabelPosition=bottom;verticalAlign=top;html=1;outlineConnect=0;fillColor=#FFEDD5;strokeColor=#EA580C;strokeWidth=2;fontSize=12;fontStyle=1;fontColor=#9A3412;" vertex="1" parent="1">
          <mxGeometry x="1270" y="160" width="55" height="90" as="geometry" />
        </mxCell>

        <!-- ACTOR: Boss (Right Bottom Child) -->
        <mxCell id="act_boss" value="Thủ lĩnh&#xa;(Boss Toa tàu)" style="shape=umlActor;verticalLabelPosition=bottom;verticalAlign=top;html=1;outlineConnect=0;fillColor=#FEF3C7;strokeColor=#D97706;strokeWidth=2;fontSize=12;fontStyle=1;fontColor=#92400E;" vertex="1" parent="1">
          <mxGeometry x="1270" y="600" width="55" height="90" as="geometry" />
        </mxCell>

        <!-- Generalization Arrows from Quái nhỏ and Boss to Enemy AI -->
        <mxCell id="gen_minion" style="endArrow=block;endFill=0;html=1;strokeColor=#DC2626;strokeWidth=1.8;edgeStyle=orthogonalEdgeStyle;rounded=0;" edge="1" parent="1" source="act_minion" target="act_enemy">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>
        <mxCell id="gen_boss" style="endArrow=block;endFill=0;html=1;strokeColor=#DC2626;strokeWidth=1.8;edgeStyle=orthogonalEdgeStyle;rounded=0;" edge="1" parent="1" source="act_boss" target="act_enemy">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- ================= 6 CORE USE CASES ================= -->
        <!-- UC_01: Tác chiến và Thi triển kỹ năng vũ khí -->
        <mxCell id="uc_01" value="&lt;b&gt;UC_01: Tác chiến &amp;amp; Thi triển&lt;br/&gt;kỹ năng vũ khí&lt;/b&gt;" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=2;fontSize=12;fontColor=#0F172A;align=center;" vertex="1" parent="sys_box">
          <mxGeometry x="50" y="80" width="240" height="75" as="geometry" />
        </mxCell>

        <!-- UC_02: Quản lý hành trang và Trang bị nhân vật (with Extension Points) -->
        <mxCell id="uc_02" value="&lt;b&gt;UC_02: Quản lý hành trang &amp;amp;&lt;br/&gt;Trang bị nhân vật&lt;/b&gt;&lt;hr style=&quot;margin:3px 0;border-top:1px dashed #0284C7;&quot;/&gt;&lt;small&gt;&lt;i&gt;extension points:&lt;/i&gt;&lt;br/&gt;Đủ 3 món cùng loại &amp;amp; phẩm cấp&lt;/small&gt;" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=2;fontSize=12;fontColor=#0F172A;align=center;" vertex="1" parent="sys_box">
          <mxGeometry x="50" y="270" width="250" height="95" as="geometry" />
        </mxCell>

        <!-- UC_03: Dung hợp nâng cấp trang bị (Lò rèn) - Extends UC_02 -->
        <mxCell id="uc_03" value="&lt;b&gt;UC_03: Dung hợp nâng cấp&lt;br/&gt;trang bị (Lò rèn 3 món)&lt;/b&gt;" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FEF3C7;strokeColor=#D97706;strokeWidth=2;fontSize=12;fontColor=#92400E;align=center;" vertex="1" parent="sys_box">
          <mxGeometry x="450" y="277" width="230" height="80" as="geometry" />
        </mxCell>

        <!-- UC_04: Lựa chọn thẻ nâng cấp khi lên cấp (Perks) -->
        <mxCell id="uc_04" value="&lt;b&gt;UC_04: Lựa chọn thẻ nâng cấp&lt;br/&gt;khi lên cấp (Roguelike Perks)&lt;/b&gt;" style="ellipse;whiteSpace=wrap;html=1;fillColor=#ECFDF5;strokeColor=#059669;strokeWidth=2;fontSize=12;fontColor=#065F46;align=center;" vertex="1" parent="sys_box">
          <mxGeometry x="50" y="490" width="250" height="85" as="geometry" />
        </mxCell>

        <!-- UC_05: Trí tuệ nhân tạo và Tấn công cảnh báo của Quái nhỏ -->
        <mxCell id="uc_05" value="&lt;b&gt;UC_05: Trí tuệ nhân tạo &amp;amp;&lt;br/&gt;Tấn công cảnh báo (Telegraph 0.35s)&lt;/b&gt;" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFF7ED;strokeColor=#EA580C;strokeWidth=2;fontSize=12;fontColor=#9A3412;align=center;" vertex="1" parent="sys_box">
          <mxGeometry x="570" y="80" width="270" height="80" as="geometry" />
        </mxCell>

        <!-- UC_06: Giao chiến Đa giai đoạn và Cuồng nộ của Boss Toa tàu (with Extension Points) -->
        <mxCell id="uc_06" value="&lt;b&gt;UC_06: Giao chiến Đa giai đoạn &amp;amp;&lt;br/&gt;Cuồng nộ của Boss Toa tàu&lt;/b&gt;&lt;hr style=&quot;margin:3px 0;border-top:1px dashed #DC2626;&quot;/&gt;&lt;small&gt;&lt;i&gt;extension points:&lt;/i&gt;&lt;br/&gt;Máu Boss &amp;le; 50% (Kích hoạt Cuồng nộ)&lt;/small&gt;" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FEF2F2;strokeColor=#DC2626;strokeWidth=2;fontSize=12;fontColor=#991B1B;align=center;" vertex="1" parent="sys_box">
          <mxGeometry x="550" y="480" width="290" height="100" as="geometry" />
        </mxCell>

        <!-- ================= ASSOCIATIONS ================= -->
        <!-- Player Associations -->
        <mxCell id="assoc_p_01" style="endArrow=none;html=1;strokeColor=#4338CA;strokeWidth=2;" edge="1" parent="1" source="act_player" target="uc_01">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>
        <mxCell id="assoc_p_02" style="endArrow=none;html=1;strokeColor=#4338CA;strokeWidth=2;" edge="1" parent="1" source="act_player" target="uc_02">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>
        <mxCell id="assoc_p_04" style="endArrow=none;html=1;strokeColor=#4338CA;strokeWidth=2;" edge="1" parent="1" source="act_player" target="uc_04">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- Quái nhỏ Association -->
        <mxCell id="assoc_m_05" style="endArrow=none;html=1;strokeColor=#EA580C;strokeWidth=2;" edge="1" parent="1" source="act_minion" target="uc_05">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- Boss Association -->
        <mxCell id="assoc_b_06" style="endArrow=none;html=1;strokeColor=#D97706;strokeWidth=2;" edge="1" parent="1" source="act_boss" target="uc_06">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- ================= RELATIONSHIPS ================= -->
        <!-- 1. UC_03 --<<extend>>--> UC_02 -->
        <mxCell id="rel_ext_fuse" value="&amp;lt;&amp;lt;extend&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#D97706;strokeWidth=1.8;endFill=0;fontSize=11;fontColor=#92400E;align=center;" edge="1" parent="sys_box" source="uc_03" target="uc_02">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- 2. UC_05 --<<include>>--> UC_01 -->
        <mxCell id="rel_inc_combat" value="&amp;lt;&amp;lt;include&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#EA580C;strokeWidth=1.8;endFill=0;fontSize=11;fontColor=#9A3412;align=center;" edge="1" parent="sys_box" source="uc_05" target="uc_01">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- 3. UC_04 --<<include>>--> UC_01 (Buffs combat) -->
        <mxCell id="rel_inc_perk_com" value="&amp;lt;&amp;lt;include&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#059669;strokeWidth=1.8;endFill=0;fontSize=11;fontColor=#065F46;align=center;" edge="1" parent="sys_box" source="uc_04" target="uc_01">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

      </root>
    </mxGraphModel>
  </diagram>
</mxfile>`;
}

// Generate high quality SVG
function generateSVG() {
  return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1480 920" width="100%" height="100%" style="background-color: #ffffff; font-family: 'Segoe UI', Arial, sans-serif;">
  <defs>
    <!-- Arrowhead markers -->
    <marker id="arr-amber" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">
      <path d="M 0 1 L 9 5 L 0 9" fill="none" stroke="#D97706" stroke-width="1.8"/>
    </marker>
    <marker id="arr-orange" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">
      <path d="M 0 1 L 9 5 L 0 9" fill="none" stroke="#EA580C" stroke-width="1.8"/>
    </marker>
    <marker id="arr-emerald" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">
      <path d="M 0 1 L 9 5 L 0 9" fill="none" stroke="#059669" stroke-width="1.8"/>
    </marker>
    <marker id="arr-gen" viewBox="0 0 12 12" refX="11" refY="6" markerWidth="9" markerHeight="9" orient="auto-start-reverse">
      <polygon points="1,1 11,6 1,11" fill="#ffffff" stroke="#DC2626" stroke-width="1.8"/>
    </marker>
    <filter id="shadow" x="-5%" y="-5%" width="110%" height="110%">
      <feDropShadow dx="2" dy="3" stdDeviation="3" flood-opacity="0.12"/>
    </filter>
  </defs>

  <!-- Title Top -->
  <text x="740" y="32" font-size="20" font-weight="bold" fill="#0F172A" text-anchor="middle">SƠ ĐỒ 06 USE CASE CỐT LÕI HỆ THỐNG GAME INFINITY DUNGEON TRAIN</text>

  <!-- ================= SYSTEM BOUNDARY ================= -->
  <rect x="240" y="55" width="960" height="780" rx="8" fill="#F0F9FF" stroke="#0284C7" stroke-width="2.5" filter="url(#shadow)"/>
  <rect x="240" y="55" width="960" height="36" rx="8" fill="#BAE6FD" stroke="#0284C7" stroke-width="1"/>
  <text x="720" y="80" font-size="16" font-weight="bold" fill="#0369A1" text-anchor="middle">Hệ thống Game Infinity Dungeon Train</text>

  <!-- ================= ACTORS ================= -->
  <!-- ACTOR: Người chơi (Left) -->
  <g transform="translate(60, 370)">
    <circle cx="45" cy="22" r="16" fill="#E0E7FF" stroke="#4338CA" stroke-width="2.5"/>
    <line x1="45" y1="38" x2="45" y2="78" stroke="#4338CA" stroke-width="2.5"/>
    <line x1="15" y1="52" x2="75" y2="52" stroke="#4338CA" stroke-width="2.5"/>
    <line x1="45" y1="78" x2="25" y2="115" stroke="#4338CA" stroke-width="2.5"/>
    <line x1="45" y1="78" x2="65" y2="115" stroke="#4338CA" stroke-width="2.5"/>
    <text x="45" y="140" font-size="14" font-weight="bold" fill="#312E81" text-anchor="middle">Người chơi</text>
    <text x="45" y="158" font-size="12" fill="#4338CA" text-anchor="middle">(Player)</text>
  </g>

  <!-- ACTOR: Kẻ địch tổng quát (Right Center) -->
  <g transform="translate(1320, 370)">
    <circle cx="45" cy="22" r="16" fill="#FEE2E2" stroke="#DC2626" stroke-width="2.5"/>
    <line x1="45" y1="38" x2="45" y2="78" stroke="#DC2626" stroke-width="2.5"/>
    <line x1="15" y1="52" x2="75" y2="52" stroke="#DC2626" stroke-width="2.5"/>
    <line x1="45" y1="78" x2="25" y2="115" stroke="#DC2626" stroke-width="2.5"/>
    <line x1="45" y1="78" x2="65" y2="115" stroke="#DC2626" stroke-width="2.5"/>
    <text x="45" y="140" font-size="14" font-weight="bold" fill="#991B1B" text-anchor="middle">Kẻ địch</text>
    <text x="45" y="158" font-size="12" fill="#DC2626" text-anchor="middle">(Enemy AI)</text>
  </g>

  <!-- ACTOR: Quái nhỏ (Right Top) -->
  <g transform="translate(1320, 140)">
    <circle cx="45" cy="18" r="14" fill="#FFEDD5" stroke="#EA580C" stroke-width="2"/>
    <line x1="45" y1="32" x2="45" y2="68" stroke="#EA580C" stroke-width="2"/>
    <line x1="20" y1="44" x2="70" y2="44" stroke="#EA580C" stroke-width="2"/>
    <line x1="45" y1="68" x2="28" y2="100" stroke="#EA580C" stroke-width="2"/>
    <line x1="45" y1="68" x2="62" y2="100" stroke="#EA580C" stroke-width="2"/>
    <text x="45" y="122" font-size="13" font-weight="bold" fill="#9A3412" text-anchor="middle">Quái nhỏ</text>
    <text x="45" y="138" font-size="11" fill="#EA580C" text-anchor="middle">(Minions &amp; Elites)</text>
  </g>

  <!-- ACTOR: Boss (Right Bottom) -->
  <g transform="translate(1320, 600)">
    <circle cx="45" cy="18" r="14" fill="#FEF3C7" stroke="#D97706" stroke-width="2"/>
    <line x1="45" y1="32" x2="45" y2="68" stroke="#D97706" stroke-width="2"/>
    <line x1="20" y1="44" x2="70" y2="44" stroke="#D97706" stroke-width="2"/>
    <line x1="45" y1="68" x2="28" y2="100" stroke="#D97706" stroke-width="2"/>
    <line x1="45" y1="68" x2="62" y2="100" stroke="#D97706" stroke-width="2"/>
    <text x="45" y="122" font-size="13" font-weight="bold" fill="#92400E" text-anchor="middle">Thủ lĩnh</text>
    <text x="45" y="138" font-size="11" fill="#D97706" text-anchor="middle">(Boss Toa tàu)</text>
  </g>

  <!-- Actor Inheritance (Generalization lines) -->
  <line x1="1365" y1="285" x2="1365" y2="366" stroke="#DC2626" stroke-width="2" marker-end="url(#arr-gen)"/>
  <line x1="1365" y1="595" x2="1365" y2="515" stroke="#DC2626" stroke-width="2" marker-end="url(#arr-gen)"/>

  <!-- ================= 6 CORE USE CASES ================= -->
  <!-- UC_01: Tác chiến & Kỹ năng vũ khí -->
  <g filter="url(#shadow)">
    <ellipse cx="420" cy="180" rx="135" ry="42" fill="#FFFFFF" stroke="#0284C7" stroke-width="2.2"/>
    <text x="420" y="176" font-size="13" font-weight="bold" fill="#0F172A" text-anchor="middle">UC_01: Tác chiến &amp; Thi triển</text>
    <text x="420" y="194" font-size="13" font-weight="bold" fill="#0F172A" text-anchor="middle">kỹ năng vũ khí</text>
  </g>

  <!-- UC_02: Quản lý hành trang & Trang bị (With Extension Point) -->
  <g filter="url(#shadow)">
    <ellipse cx="420" cy="380" rx="140" ry="50" fill="#FFFFFF" stroke="#0284C7" stroke-width="2.2"/>
    <text x="420" y="362" font-size="13" font-weight="bold" fill="#0F172A" text-anchor="middle">UC_02: Quản lý hành trang &amp;</text>
    <text x="420" y="380" font-size="13" font-weight="bold" fill="#0F172A" text-anchor="middle">Trang bị nhân vật</text>
    <line x1="310" y1="390" x2="530" y2="390" stroke="#0284C7" stroke-width="1" stroke-dasharray="3,2"/>
    <text x="420" y="405" font-size="10.5" font-style="italic" fill="#64748B" text-anchor="middle">extension points:</text>
    <text x="420" y="420" font-size="10.5" fill="#0369A1" text-anchor="middle">Đủ 3 món cùng loại &amp; phẩm cấp</text>
  </g>

  <!-- UC_03: Dung hợp lò rèn (Extends UC_02) -->
  <g filter="url(#shadow)">
    <ellipse cx="800" cy="380" rx="130" ry="44" fill="#FEF3C7" stroke="#D97706" stroke-width="2.2"/>
    <text x="800" y="375" font-size="13" font-weight="bold" fill="#92400E" text-anchor="middle">UC_03: Dung hợp nâng cấp</text>
    <text x="800" y="394" font-size="13" font-weight="bold" fill="#92400E" text-anchor="middle">trang bị (Lò rèn 3 món)</text>
  </g>

  <!-- UC_04: Lựa chọn thẻ Roguelike Perks -->
  <g filter="url(#shadow)">
    <ellipse cx="420" cy="620" rx="140" ry="46" fill="#ECFDF5" stroke="#059669" stroke-width="2.2"/>
    <text x="420" y="615" font-size="13" font-weight="bold" fill="#065F46" text-anchor="middle">UC_04: Lựa chọn thẻ nâng cấp</text>
    <text x="420" y="633" font-size="13" font-weight="bold" fill="#065F46" text-anchor="middle">khi lên cấp (Roguelike Perks)</text>
  </g>

  <!-- UC_05: Quái nhỏ Telegraph Attack -->
  <g filter="url(#shadow)">
    <ellipse cx="940" cy="180" rx="150" ry="45" fill="#FFF7ED" stroke="#EA580C" stroke-width="2.2"/>
    <text x="940" y="174" font-size="13" font-weight="bold" fill="#9A3412" text-anchor="middle">UC_05: Trí tuệ nhân tạo &amp;</text>
    <text x="940" y="194" font-size="12" fill="#9A3412" text-anchor="middle">Tấn công cảnh báo (Telegraph 0.35s)</text>
  </g>

  <!-- UC_06: Boss Fight & Enrage (With Extension Point) -->
  <g filter="url(#shadow)">
    <ellipse cx="940" cy="620" rx="155" ry="52" fill="#FEF2F2" stroke="#DC2626" stroke-width="2.2"/>
    <text x="940" y="602" font-size="13" font-weight="bold" fill="#991B1B" text-anchor="middle">UC_06: Giao chiến Đa giai đoạn &amp;</text>
    <text x="940" y="620" font-size="13" font-weight="bold" fill="#991B1B" text-anchor="middle">Cuồng nộ của Boss Toa tàu</text>
    <line x1="820" y1="630" x2="1060" y2="630" stroke="#DC2626" stroke-width="1" stroke-dasharray="3,2"/>
    <text x="940" y="645" font-size="10.5" font-style="italic" fill="#64748B" text-anchor="middle">extension points:</text>
    <text x="940" y="660" font-size="10.5" fill="#991B1B" text-anchor="middle">Máu Boss &le; 50% (Kích hoạt Cuồng nộ)</text>
  </g>

  <!-- ================= ASSOCIATIONS (SOLID LINES) ================= -->
  <!-- Player -> Use cases -->
  <line x1="125" y1="400" x2="305" y2="200" stroke="#4338CA" stroke-width="2"/>
  <line x1="135" y1="420" x2="282" y2="380" stroke="#4338CA" stroke-width="2"/>
  <line x1="125" y1="440" x2="305" y2="600" stroke="#4338CA" stroke-width="2"/>

  <!-- Quái nhỏ -> UC_05 -->
  <line x1="1320" y1="180" x2="1092" y2="180" stroke="#EA580C" stroke-width="2"/>

  <!-- Boss -> UC_06 -->
  <line x1="1320" y1="620" x2="1098" y2="620" stroke="#D97706" stroke-width="2"/>

  <!-- ================= RELATIONSHIPS ================= -->
  <!-- 1. UC_03 --<<extend>>--> UC_02 -->
  <line x1="670" y1="380" x2="563" y2="380" stroke="#D97706" stroke-width="1.8" stroke-dasharray="5,4" marker-end="url(#arr-amber)"/>
  <text x="618" y="370" font-size="11" font-weight="bold" fill="#D97706" text-anchor="middle">&lt;&lt;extend&gt;&gt;</text>

  <!-- 2. UC_05 --<<include>>--> UC_01 -->
  <line x1="788" y1="180" x2="558" y2="180" stroke="#EA580C" stroke-width="1.8" stroke-dasharray="5,4" marker-end="url(#arr-orange)"/>
  <text x="670" y="170" font-size="11" font-weight="bold" fill="#EA580C" text-anchor="middle">&lt;&lt;include&gt;&gt;</text>

  <!-- 3. UC_04 --<<include>>--> UC_01 -->
  <line x1="420" y1="574" x2="420" y2="225" stroke="#059669" stroke-width="1.8" stroke-dasharray="5,4" marker-end="url(#arr-emerald)"/>
  <text x="465" y="475" font-size="11" font-weight="bold" fill="#059669" text-anchor="middle">&lt;&lt;include&gt;&gt;</text>

  <!-- Caption Underneath -->
  <text x="720" y="875" font-size="15" font-style="italic" font-weight="bold" fill="#1E293B" text-anchor="middle">Hình 2.2. Biểu đồ Use Case phân rã 06 chức năng cốt lõi của hệ thống</text>
</svg>`;
}

// Write files
const docsDir = path.resolve(__dirname, '..', 'docs');
const drawioPath = path.join(docsDir, 'so_do_6_usecase_cot_loi.drawio');
const svgPath = path.join(docsDir, 'so_do_6_usecase_cot_loi.svg');

fs.writeFileSync(drawioPath, generateDrawioXML(), 'utf8');
fs.writeFileSync(svgPath, generateSVG(), 'utf8');

console.log('Generated 6 core use cases diagram successfully!');
