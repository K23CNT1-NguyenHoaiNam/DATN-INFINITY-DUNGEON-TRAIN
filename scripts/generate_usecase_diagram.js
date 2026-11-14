const fs = require('fs');
const path = require('path');

// Dimensions and Layout
const width = 1450;
const height = 980;

// System Box
const sysX = 260;
const sysY = 50;
const sysW = 880;
const sysH = 880;

// Draw.io XML Generator
function generateDrawioXML() {
  return `<?xml version="1.0" encoding="UTF-8"?>
<mxfile host="app.diagrams.net" modified="${new Date().toISOString()}" agent="Antigravity" version="21.0.0" type="device">
  <diagram id="usecase-diagram" name="Sơ đồ use case Tổng quát">
    <mxGraphModel dx="1600" dy="1000" grid="1" gridSize="10" guides="1" tooltips="1" connect="1" arrows="1" fold="1" page="1" pageScale="1" pageWidth="1600" pageHeight="1100" math="0" shadow="0">
      <root>
        <mxCell id="0" />
        <mxCell id="1" parent="0" />

        <!-- System Boundary Box -->
        <mxCell id="sys_box" value="Hệ thống Game Infinity Dungeon Train" style="swimlane;whiteSpace=wrap;html=1;startSize=32;horizontal=1;containerType=tree;fillColor=#E0F2FE;strokeColor=#0284C7;strokeWidth=2;fontSize=15;fontStyle=1;fontColor=#0369A1;align=center;" vertex="1" parent="1">
          <mxGeometry x="${sysX}" y="${sysY}" width="${sysW}" height="${sysH}" as="geometry" />
        </mxCell>

        <!-- ACTOR: Người chơi (Left) -->
        <mxCell id="act_player" value="Người chơi&#xa;(Player)" style="shape=umlActor;verticalLabelPosition=bottom;verticalAlign=top;html=1;outlineConnect=0;fillColor=#E0E7FF;strokeColor=#4338CA;strokeWidth=2;fontSize=13;fontStyle=1;fontColor=#312E81;" vertex="1" parent="1">
          <mxGeometry x="80" y="440" width="60" height="100" as="geometry" />
        </mxCell>

        <!-- ACTOR: Kẻ địch cha (Right Generalization) -->
        <mxCell id="act_enemy" value="Kẻ địch (Enemy AI)" style="shape=umlActor;verticalLabelPosition=bottom;verticalAlign=top;html=1;outlineConnect=0;fillColor=#FEE2E2;strokeColor=#DC2626;strokeWidth=2;fontSize=13;fontStyle=1;fontColor=#991B1B;" vertex="1" parent="1">
          <mxGeometry x="1270" y="440" width="60" height="100" as="geometry" />
        </mxCell>

        <!-- ACTOR: Quái nhỏ (Right Top Child) -->
        <mxCell id="act_minion" value="Quái nhỏ&#xa;(Minion &amp; Elite)" style="shape=umlActor;verticalLabelPosition=bottom;verticalAlign=top;html=1;outlineConnect=0;fillColor=#FFEDD5;strokeColor=#EA580C;strokeWidth=2;fontSize=12;fontStyle=1;fontColor=#9A3412;" vertex="1" parent="1">
          <mxGeometry x="1270" y="210" width="55" height="90" as="geometry" />
        </mxCell>

        <!-- ACTOR: Boss (Right Bottom Child) -->
        <mxCell id="act_boss" value="Thủ lĩnh&#xa;(Boss Toa tàu)" style="shape=umlActor;verticalLabelPosition=bottom;verticalAlign=top;html=1;outlineConnect=0;fillColor=#FEF3C7;strokeColor=#D97706;strokeWidth=2;fontSize=12;fontStyle=1;fontColor=#92400E;" vertex="1" parent="1">
          <mxGeometry x="1270" y="690" width="55" height="90" as="geometry" />
        </mxCell>

        <!-- Generalization Arrows from Quái nhỏ and Boss to Enemy AI -->
        <mxCell id="gen_minion" style="endArrow=block;endFill=0;html=1;strokeColor=#DC2626;strokeWidth=1.5;edgeStyle=orthogonalEdgeStyle;rounded=0;" edge="1" parent="1" source="act_minion" target="act_enemy">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>
        <mxCell id="gen_boss" style="endArrow=block;endFill=0;html=1;strokeColor=#DC2626;strokeWidth=1.5;edgeStyle=orthogonalEdgeStyle;rounded=0;" edge="1" parent="1" source="act_boss" target="act_enemy">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- USE CASES: Player Area -->
        <!-- UC01: Khởi tạo ván chơi & Chọn vũ khí -->
        <mxCell id="uc_start" value="Khởi tạo ván chơi &amp;&#xa;Chọn vũ khí ban đầu" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=1.5;fontSize=12;fontStyle=1;fontColor=#0F172A;" vertex="1" parent="sys_box">
          <mxGeometry x="40" y="50" width="180" height="60" as="geometry" />
        </mxCell>

        <!-- UC02: Di chuyển & Lướt né đòn -->
        <mxCell id="uc_move" value="Điều khiển di chuyển &amp;&#xa;Lướt né đòn (Dash)" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=1.5;fontSize=12;fontStyle=0;fontColor=#0F172A;" vertex="1" parent="sys_box">
          <mxGeometry x="40" y="150" width="180" height="60" as="geometry" />
        </mxCell>

        <!-- UC03: Chiến đấu & Sử dụng kỹ năng -->
        <mxCell id="uc_combat" value="Tấn công &amp; Thi triển&#xa;kỹ năng vũ khí" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=1.5;fontSize=12;fontStyle=1;fontColor=#0F172A;" vertex="1" parent="sys_box">
          <mxGeometry x="270" y="150" width="180" height="60" as="geometry" />
        </mxCell>

        <!-- UC08: Sử dụng dược phẩm hồi phục -->
        <mxCell id="uc_potion" value="Sử dụng dược phẩm&#xa;hồi phục (Máu/Mana)" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=1.5;fontSize=12;fontStyle=0;fontColor=#0F172A;" vertex="1" parent="sys_box">
          <mxGeometry x="270" y="50" width="180" height="60" as="geometry" />
        </mxCell>

        <!-- UC04: Quản lý hành trang & Trang bị với Extension Points -->
        <mxCell id="uc_inv" value="&lt;b&gt;Quản lý hành trang &amp;amp; Trang bị&lt;/b&gt;&lt;hr style=&quot;margin:2px 0;border-top:1px dashed #0284C7;&quot;/&gt;&lt;small&gt;&lt;i&gt;extension points:&lt;/i&gt;&lt;br/&gt;Đủ 3 món cùng phẩm cấp&lt;/small&gt;" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=1.5;fontSize=11;fontStyle=0;fontColor=#0F172A;align=center;" vertex="1" parent="sys_box">
          <mxGeometry x="40" y="270" width="190" height="80" as="geometry" />
        </mxCell>

        <!-- UC05: Dung hợp trang bị -->
        <mxCell id="uc_fuse" value="Dung hợp nâng cấp&#xa;trang bị (Lò rèn)" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=1.5;fontSize=12;fontStyle=0;fontColor=#0F172A;" vertex="1" parent="sys_box">
          <mxGeometry x="280" y="280" width="170" height="60" as="geometry" />
        </mxCell>

        <!-- UC06: Thu thập EXP & Lên cấp -->
        <mxCell id="uc_exp" value="Thu thập điểm EXP &amp;&#xa;Nâng cấp độ nhân vật" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=1.5;fontSize=12;fontStyle=1;fontColor=#0F172A;" vertex="1" parent="sys_box">
          <mxGeometry x="40" y="420" width="180" height="60" as="geometry" />
        </mxCell>

        <!-- UC07: Chọn thẻ nâng cấp Roguelike -->
        <mxCell id="uc_perk" value="Lựa chọn 1 trong 3&#xa;thẻ nâng cấp (Perks)" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=1.5;fontSize=12;fontStyle=0;fontColor=#0F172A;" vertex="1" parent="sys_box">
          <mxGeometry x="280" y="420" width="170" height="60" as="geometry" />
        </mxCell>

        <!-- UC09: Tương tác môi trường & Mở rương -->
        <mxCell id="uc_interact" value="Tương tác môi trường &amp;&#xa;Mở hòm rương báu" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=1.5;fontSize=12;fontStyle=0;fontColor=#0F172A;" vertex="1" parent="sys_box">
          <mxGeometry x="40" y="550" width="180" height="60" as="geometry" />
        </mxCell>

        <!-- USE CASES: Quái nhỏ (Minion & Elite AI) -->
        <!-- UC10: Sinh quái theo đợt & Tăng tiến độ khó -->
        <mxCell id="uc_spawn" value="Sinh quái theo đợt &amp;&#xa;Tăng tiến độ khó toa tàu" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#EA580C;strokeWidth=1.5;fontSize=12;fontStyle=0;fontColor=#0F172A;" vertex="1" parent="sys_box">
          <mxGeometry x="640" y="90" width="190" height="60" as="geometry" />
        </mxCell>

        <!-- UC11: Dò đường & Truy đuổi người chơi -->
        <mxCell id="uc_pathfind" value="Dò đường &amp; Truy đuổi&#xa;(AI Pathfinding)" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#EA580C;strokeWidth=1.5;fontSize=12;fontStyle=0;fontColor=#0F172A;" vertex="1" parent="sys_box">
          <mxGeometry x="640" y="190" width="180" height="60" as="geometry" />
        </mxCell>

        <!-- UC12: Tấn công cảnh báo (Telegraph) -->
        <mxCell id="uc_telegraph" value="Tấn công cảnh báo&#xa;(Telegraph nhấp nháy đỏ)" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#EA580C;strokeWidth=1.5;fontSize=12;fontStyle=1;fontColor=#0F172A;" vertex="1" parent="sys_box">
          <mxGeometry x="470" y="210" width="180" height="60" as="geometry" />
        </mxCell>

        <!-- UC13: Rơi hạt EXP & Dược phẩm khi chết -->
        <mxCell id="uc_drop" value="Rơi hạt kinh nghiệm (EXP)&#xa;&amp; Dược phẩm / Trang bị" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#EA580C;strokeWidth=1.5;fontSize=12;fontStyle=0;fontColor=#0F172A;" vertex="1" parent="sys_box">
          <mxGeometry x="580" y="350" width="190" height="60" as="geometry" />
        </mxCell>

        <!-- USE CASES: Boss AI -->
        <!-- UC14: Phong tỏa toa tàu & Hiển thị Boss Bar -->
        <mxCell id="uc_boss_lock" value="Phong tỏa toa tàu &amp;&#xa;Hiển thị Boss Health Bar" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#D97706;strokeWidth=1.5;fontSize=12;fontStyle=0;fontColor=#0F172A;" vertex="1" parent="sys_box">
          <mxGeometry x="640" y="570" width="190" height="60" as="geometry" />
        </mxCell>

        <!-- UC15: Thi triển chiêu thức diện rộng & Mưa đạn with Extension Points -->
        <mxCell id="uc_boss_skill" value="&lt;b&gt;Thi triển chiêu thức AoE &amp;amp; Mưa đạn&lt;/b&gt;&lt;hr style=&quot;margin:2px 0;border-top:1px dashed #D97706;&quot;/&gt;&lt;small&gt;&lt;i&gt;extension points:&lt;/i&gt;&lt;br/&gt;Máu Boss &amp;le; 50%&lt;br/&gt;Đến mốc triệu hồi viện binh&lt;/small&gt;" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#D97706;strokeWidth=1.5;fontSize=11;fontStyle=0;fontColor=#0F172A;align=center;" vertex="1" parent="sys_box">
          <mxGeometry x="630" y="680" width="210" height="85" as="geometry" />
        </mxCell>

        <!-- UC16: Kích hoạt trạng thái Cuồng nộ -->
        <mxCell id="uc_enrage" value="Kích hoạt trạng thái&#xa;Cuồng nộ (Enrage Phase)" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#D97706;strokeWidth=1.5;fontSize=12;fontStyle=0;fontColor=#0F172A;" vertex="1" parent="sys_box">
          <mxGeometry x="380" y="680" width="170" height="60" as="geometry" />
        </mxCell>

        <!-- UC17: Triệu hồi quái đệ trợ chiến -->
        <mxCell id="uc_summon" value="Triệu hồi quái nhỏ trợ chiến&#xa;(Summon Minion Adds)" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#D97706;strokeWidth=1.5;fontSize=12;fontStyle=0;fontColor=#0F172A;" vertex="1" parent="sys_box">
          <mxGeometry x="380" y="780" width="180" height="60" as="geometry" />
        </mxCell>

        <!-- UC18: Mở khóa toa tàu & Trao Rương Hoàng Kim -->
        <mxCell id="uc_boss_reward" value="Mở khóa toa tiếp theo &amp;&#xa;Trao thưởng Rương Hoàng Kim" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#D97706;strokeWidth=1.5;fontSize=12;fontStyle=1;fontColor=#0F172A;" vertex="1" parent="sys_box">
          <mxGeometry x="610" y="800" width="220" height="65" as="geometry" />
        </mxCell>

        <!-- ACTOR TO USE CASE ASSOCIATIONS (SOLID LINES) -->
        <!-- Player Associations -->
        <mxCell id="assoc_p_start" style="endArrow=none;html=1;strokeColor=#4338CA;strokeWidth=1.5;" edge="1" parent="1" source="act_player" target="uc_start">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>
        <mxCell id="assoc_p_move" style="endArrow=none;html=1;strokeColor=#4338CA;strokeWidth=1.5;" edge="1" parent="1" source="act_player" target="uc_move">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>
        <mxCell id="assoc_p_combat" style="endArrow=none;html=1;strokeColor=#4338CA;strokeWidth=1.5;" edge="1" parent="1" source="act_player" target="uc_combat">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>
        <mxCell id="assoc_p_inv" style="endArrow=none;html=1;strokeColor=#4338CA;strokeWidth=1.5;" edge="1" parent="1" source="act_player" target="uc_inv">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>
        <mxCell id="assoc_p_exp" style="endArrow=none;html=1;strokeColor=#4338CA;strokeWidth=1.5;" edge="1" parent="1" source="act_player" target="uc_exp">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>
        <mxCell id="assoc_p_interact" style="endArrow=none;html=1;strokeColor=#4338CA;strokeWidth=1.5;" edge="1" parent="1" source="act_player" target="uc_interact">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- Quái nhỏ Associations -->
        <mxCell id="assoc_m_spawn" style="endArrow=none;html=1;strokeColor=#EA580C;strokeWidth=1.5;" edge="1" parent="1" source="act_minion" target="uc_spawn">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>
        <mxCell id="assoc_m_path" style="endArrow=none;html=1;strokeColor=#EA580C;strokeWidth=1.5;" edge="1" parent="1" source="act_minion" target="uc_pathfind">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>
        <mxCell id="assoc_m_tel" style="endArrow=none;html=1;strokeColor=#EA580C;strokeWidth=1.5;" edge="1" parent="1" source="act_minion" target="uc_telegraph">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>
        <mxCell id="assoc_m_drop" style="endArrow=none;html=1;strokeColor=#EA580C;strokeWidth=1.5;" edge="1" parent="1" source="act_minion" target="uc_drop">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- Boss Associations -->
        <mxCell id="assoc_b_lock" style="endArrow=none;html=1;strokeColor=#D97706;strokeWidth=1.5;" edge="1" parent="1" source="act_boss" target="uc_boss_lock">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>
        <mxCell id="assoc_b_skill" style="endArrow=none;html=1;strokeColor=#D97706;strokeWidth=1.5;" edge="1" parent="1" source="act_boss" target="uc_boss_skill">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>
        <mxCell id="assoc_b_rew" style="endArrow=none;html=1;strokeColor=#D97706;strokeWidth=1.5;" edge="1" parent="1" source="act_boss" target="uc_boss_reward">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- RELATIONSHIPS: <<include>> and <<extend>> -->
        <!-- 1. Combat <<include>> Move/Dash -->
        <mxCell id="rel_inc_move" value="&amp;lt;&amp;lt;include&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#0284C7;strokeWidth=1.5;endFill=0;fontSize=11;fontColor=#0369A1;align=center;" edge="1" parent="sys_box" source="uc_combat" target="uc_move">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- 2. Potion <<extend>> Combat -->
        <mxCell id="rel_ext_potion" value="&amp;lt;&amp;lt;extend&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#0284C7;strokeWidth=1.5;endFill=0;fontSize=11;fontColor=#0369A1;align=center;" edge="1" parent="sys_box" source="uc_potion" target="uc_combat">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- 3. Fuse <<extend>> Inventory -->
        <mxCell id="rel_ext_fuse" value="&amp;lt;&amp;lt;extend&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#0284C7;strokeWidth=1.5;endFill=0;fontSize=11;fontColor=#0369A1;align=center;" edge="1" parent="sys_box" source="uc_fuse" target="uc_inv">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- 4. EXP <<include>> Select Perk -->
        <mxCell id="rel_inc_perk" value="&amp;lt;&amp;lt;include&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#0284C7;strokeWidth=1.5;endFill=0;fontSize=11;fontColor=#0369A1;align=center;" edge="1" parent="sys_box" source="uc_exp" target="uc_perk">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- 5. Drop <<include>> EXP -->
        <mxCell id="rel_inc_drop_exp" value="&amp;lt;&amp;lt;include&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#EA580C;strokeWidth=1.5;endFill=0;fontSize=11;fontColor=#9A3412;align=center;" edge="1" parent="sys_box" source="uc_drop" target="uc_exp">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- 6. Telegraph attack interacts with Combat -->
        <mxCell id="rel_inc_tel_com" value="&amp;lt;&amp;lt;include&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#EA580C;strokeWidth=1.5;endFill=0;fontSize=11;fontColor=#9A3412;align=center;" edge="1" parent="sys_box" source="uc_telegraph" target="uc_combat">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- 7. Enrage <<extend>> Boss AoE Skill -->
        <mxCell id="rel_ext_enrage" value="&amp;lt;&amp;lt;extend&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#D97706;strokeWidth=1.5;endFill=0;fontSize=11;fontColor=#92400E;align=center;" edge="1" parent="sys_box" source="uc_enrage" target="uc_boss_skill">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- 8. Summon Adds <<extend>> Boss AoE Skill -->
        <mxCell id="rel_ext_summon" value="&amp;lt;&amp;lt;extend&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#D97706;strokeWidth=1.5;endFill=0;fontSize=11;fontColor=#92400E;align=center;" edge="1" parent="sys_box" source="uc_summon" target="uc_boss_skill">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- 9. Boss Reward <<include>> Interact Chest -->
        <mxCell id="rel_inc_boss_chest" value="&amp;lt;&amp;lt;include&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#D97706;strokeWidth=1.5;endFill=0;fontSize=11;fontColor=#92400E;align=center;" edge="1" parent="sys_box" source="uc_boss_reward" target="uc_interact">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

      </root>
    </mxGraphModel>
  </diagram>
</mxfile>`;
}

// Generate SVG version for high quality preview / report embedding
function generateSVG() {
  return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1480 1020" width="100%" height="100%" style="background-color: #ffffff; font-family: 'Segoe UI', Arial, sans-serif;">
  <defs>
    <!-- Arrowhead markers -->
    <marker id="arrow-include" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">
      <path d="M 0 1 L 9 5 L 0 9" fill="none" stroke="#0284C7" stroke-width="1.8"/>
    </marker>
    <marker id="arrow-include-orange" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">
      <path d="M 0 1 L 9 5 L 0 9" fill="none" stroke="#EA580C" stroke-width="1.8"/>
    </marker>
    <marker id="arrow-extend-gold" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">
      <path d="M 0 1 L 9 5 L 0 9" fill="none" stroke="#D97706" stroke-width="1.8"/>
    </marker>
    <marker id="arrow-gen" viewBox="0 0 12 12" refX="11" refY="6" markerWidth="9" markerHeight="9" orient="auto-start-reverse">
      <polygon points="1,1 11,6 1,11" fill="#ffffff" stroke="#DC2626" stroke-width="1.8"/>
    </marker>
    <!-- Drop Shadow Filter -->
    <filter id="shadow" x="-5%" y="-5%" width="110%" height="110%">
      <feDropShadow dx="2" dy="3" stdDeviation="3" flood-opacity="0.12"/>
    </filter>
  </defs>

  <!-- Title Top -->
  <text x="740" y="32" font-size="20" font-weight="bold" fill="#0F172A" text-anchor="middle">SƠ ĐỒ USE CASE TỔNG QUÁT HỆ THỐNG GAME INFINITY DUNGEON TRAIN</text>

  <!-- ================= SYSTEM BOUNDARY ================= -->
  <rect x="250" y="55" width="940" height="910" rx="8" fill="#F0F9FF" stroke="#0284C7" stroke-width="2.5" filter="url(#shadow)"/>
  <rect x="250" y="55" width="940" height="36" rx="8" fill="#BAE6FD" stroke="#0284C7" stroke-width="1"/>
  <text x="720" y="80" font-size="16" font-weight="bold" fill="#0369A1" text-anchor="middle">Hệ thống Game Infinity Dungeon Train</text>

  <!-- ================= ACTORS ================= -->
  <!-- ACTOR: Người chơi (Left) -->
  <g transform="translate(60, 440)">
    <circle cx="45" cy="22" r="16" fill="#E0E7FF" stroke="#4338CA" stroke-width="2.5"/>
    <line x1="45" y1="38" x2="45" y2="78" stroke="#4338CA" stroke-width="2.5"/>
    <line x1="15" y1="52" x2="75" y2="52" stroke="#4338CA" stroke-width="2.5"/>
    <line x1="45" y1="78" x2="25" y2="115" stroke="#4338CA" stroke-width="2.5"/>
    <line x1="45" y1="78" x2="65" y2="115" stroke="#4338CA" stroke-width="2.5"/>
    <text x="45" y="140" font-size="14" font-weight="bold" fill="#312E81" text-anchor="middle">Người chơi</text>
    <text x="45" y="158" font-size="12" fill="#4338CA" text-anchor="middle">(Player)</text>
  </g>

  <!-- ACTOR: Kẻ địch tổng quát (Right Center) -->
  <g transform="translate(1310, 440)">
    <circle cx="45" cy="22" r="16" fill="#FEE2E2" stroke="#DC2626" stroke-width="2.5"/>
    <line x1="45" y1="38" x2="45" y2="78" stroke="#DC2626" stroke-width="2.5"/>
    <line x1="15" y1="52" x2="75" y2="52" stroke="#DC2626" stroke-width="2.5"/>
    <line x1="45" y1="78" x2="25" y2="115" stroke="#DC2626" stroke-width="2.5"/>
    <line x1="45" y1="78" x2="65" y2="115" stroke="#DC2626" stroke-width="2.5"/>
    <text x="45" y="140" font-size="14" font-weight="bold" fill="#991B1B" text-anchor="middle">Kẻ địch</text>
    <text x="45" y="158" font-size="12" fill="#DC2626" text-anchor="middle">(Enemy AI)</text>
  </g>

  <!-- ACTOR: Quái nhỏ (Right Top) -->
  <g transform="translate(1310, 190)">
    <circle cx="45" cy="18" r="14" fill="#FFEDD5" stroke="#EA580C" stroke-width="2"/>
    <line x1="45" y1="32" x2="45" y2="68" stroke="#EA580C" stroke-width="2"/>
    <line x1="20" y1="44" x2="70" y2="44" stroke="#EA580C" stroke-width="2"/>
    <line x1="45" y1="68" x2="28" y2="100" stroke="#EA580C" stroke-width="2"/>
    <line x1="45" y1="68" x2="62" y2="100" stroke="#EA580C" stroke-width="2"/>
    <text x="45" y="122" font-size="13" font-weight="bold" fill="#9A3412" text-anchor="middle">Quái nhỏ</text>
    <text x="45" y="138" font-size="11" fill="#EA580C" text-anchor="middle">(Minions &amp; Elites)</text>
  </g>

  <!-- ACTOR: Boss (Right Bottom) -->
  <g transform="translate(1310, 690)">
    <circle cx="45" cy="18" r="14" fill="#FEF3C7" stroke="#D97706" stroke-width="2"/>
    <line x1="45" y1="32" x2="45" y2="68" stroke="#D97706" stroke-width="2"/>
    <line x1="20" y1="44" x2="70" y2="44" stroke="#D97706" stroke-width="2"/>
    <line x1="45" y1="68" x2="28" y2="100" stroke="#D97706" stroke-width="2"/>
    <line x1="45" y1="68" x2="62" y2="100" stroke="#D97706" stroke-width="2"/>
    <text x="45" y="122" font-size="13" font-weight="bold" fill="#92400E" text-anchor="middle">Thủ lĩnh</text>
    <text x="45" y="138" font-size="11" fill="#D97706" text-anchor="middle">(Boss Toa tàu)</text>
  </g>

  <!-- Actor Inheritance (Generalization lines) -->
  <line x1="1355" y1="335" x2="1355" y2="436" stroke="#DC2626" stroke-width="2" marker-end="url(#arrow-gen)"/>
  <line x1="1355" y1="685" x2="1355" y2="600" stroke="#DC2626" stroke-width="2" marker-end="url(#arrow-gen)"/>

  <!-- ================= USE CASES ================= -->
  <!-- UC01: Khởi tạo ván chơi -->
  <g filter="url(#shadow)">
    <ellipse cx="380" cy="135" rx="95" ry="30" fill="#FFFFFF" stroke="#0284C7" stroke-width="1.8"/>
    <text x="380" y="132" font-size="12" font-weight="bold" fill="#0F172A" text-anchor="middle">Khởi tạo ván chơi &amp;</text>
    <text x="380" y="148" font-size="12" fill="#0F172A" text-anchor="middle">Chọn vũ khí ban đầu</text>
  </g>

  <!-- UC02: Di chuyển & Dash -->
  <g filter="url(#shadow)">
    <ellipse cx="380" cy="225" rx="95" ry="30" fill="#FFFFFF" stroke="#0284C7" stroke-width="1.8"/>
    <text x="380" y="222" font-size="12" fill="#0F172A" text-anchor="middle">Điều khiển di chuyển &amp;</text>
    <text x="380" y="238" font-size="12" fill="#0F172A" text-anchor="middle">Lướt né đòn (Dash)</text>
  </g>

  <!-- UC03: Chiến đấu & Kỹ năng vũ khí -->
  <g filter="url(#shadow)">
    <ellipse cx="615" cy="225" rx="98" ry="30" fill="#FFFFFF" stroke="#0284C7" stroke-width="2"/>
    <text x="615" y="222" font-size="12" font-weight="bold" fill="#0F172A" text-anchor="middle">Tấn công &amp; Thi triển</text>
    <text x="615" y="238" font-size="12" font-weight="bold" fill="#0F172A" text-anchor="middle">kỹ năng vũ khí</text>
  </g>

  <!-- UC08: Dược phẩm hồi phục -->
  <g filter="url(#shadow)">
    <ellipse cx="615" cy="135" rx="95" ry="30" fill="#FFFFFF" stroke="#0284C7" stroke-width="1.8"/>
    <text x="615" y="132" font-size="12" fill="#0F172A" text-anchor="middle">Sử dụng dược phẩm</text>
    <text x="615" y="148" font-size="12" fill="#0F172A" text-anchor="middle">hồi phục (Máu/Mana)</text>
  </g>

  <!-- UC04: Quản lý hành trang & Trang bị (Có Extension Point) -->
  <g filter="url(#shadow)">
    <ellipse cx="380" cy="350" rx="100" ry="42" fill="#FFFFFF" stroke="#0284C7" stroke-width="2"/>
    <text x="380" y="334" font-size="12" font-weight="bold" fill="#0F172A" text-anchor="middle">Quản lý hành trang &amp; Đồ</text>
    <line x1="295" y1="344" x2="465" y2="344" stroke="#0284C7" stroke-width="1" stroke-dasharray="3,2"/>
    <text x="380" y="358" font-size="10" font-style="italic" fill="#64748B" text-anchor="middle">extension points:</text>
    <text x="380" y="372" font-size="10" fill="#0369A1" text-anchor="middle">Đủ 3 món cùng phẩm cấp</text>
  </g>

  <!-- UC05: Dung hợp trang bị -->
  <g filter="url(#shadow)">
    <ellipse cx="625" cy="350" rx="92" ry="30" fill="#FFFFFF" stroke="#0284C7" stroke-width="1.8"/>
    <text x="625" y="347" font-size="12" fill="#0F172A" text-anchor="middle">Dung hợp nâng cấp</text>
    <text x="625" y="363" font-size="12" fill="#0F172A" text-anchor="middle">trang bị (Lò rèn)</text>
  </g>

  <!-- UC06: Thu thập EXP & Lên cấp -->
  <g filter="url(#shadow)">
    <ellipse cx="380" cy="485" rx="95" ry="30" fill="#FFFFFF" stroke="#0284C7" stroke-width="2"/>
    <text x="380" y="482" font-size="12" font-weight="bold" fill="#0F172A" text-anchor="middle">Thu thập điểm EXP &amp;</text>
    <text x="380" y="498" font-size="12" font-weight="bold" fill="#0F172A" text-anchor="middle">Nâng cấp độ nhân vật</text>
  </g>

  <!-- UC07: Chọn thẻ nâng cấp Perks -->
  <g filter="url(#shadow)">
    <ellipse cx="625" cy="485" rx="92" ry="30" fill="#FFFFFF" stroke="#0284C7" stroke-width="1.8"/>
    <text x="625" y="482" font-size="12" fill="#0F172A" text-anchor="middle">Lựa chọn 1 trong 3</text>
    <text x="625" y="498" font-size="12" fill="#0F172A" text-anchor="middle">thẻ nâng cấp (Perks)</text>
  </g>

  <!-- UC09: Tương tác môi trường & Mở rương -->
  <g filter="url(#shadow)">
    <ellipse cx="380" cy="600" rx="95" ry="30" fill="#FFFFFF" stroke="#0284C7" stroke-width="1.8"/>
    <text x="380" y="597" font-size="12" fill="#0F172A" text-anchor="middle">Tương tác môi trường &amp;</text>
    <text x="380" y="613" font-size="12" fill="#0F172A" text-anchor="middle">Mở hòm rương báu</text>
  </g>

  <!-- UC10: Sinh quái theo đợt -->
  <g filter="url(#shadow)">
    <ellipse cx="1020" cy="145" rx="95" ry="30" fill="#FFFFFF" stroke="#EA580C" stroke-width="1.8"/>
    <text x="1020" y="142" font-size="12" fill="#0F172A" text-anchor="middle">Sinh quái theo đợt &amp;</text>
    <text x="1020" y="158" font-size="12" fill="#0F172A" text-anchor="middle">Tăng tiến độ khó toa tàu</text>
  </g>

  <!-- UC11: Dò đường & Truy đuổi AI -->
  <g filter="url(#shadow)">
    <ellipse cx="1020" cy="245" rx="92" ry="30" fill="#FFFFFF" stroke="#EA580C" stroke-width="1.8"/>
    <text x="1020" y="242" font-size="12" fill="#0F172A" text-anchor="middle">Dò đường &amp; Truy đuổi</text>
    <text x="1020" y="258" font-size="12" fill="#0F172A" text-anchor="middle">(AI Pathfinding)</text>
  </g>

  <!-- UC12: Tấn công cảnh báo Telegraph -->
  <g filter="url(#shadow)">
    <ellipse cx="835" cy="245" rx="92" ry="30" fill="#FFFFFF" stroke="#EA580C" stroke-width="2"/>
    <text x="835" y="242" font-size="12" font-weight="bold" fill="#0F172A" text-anchor="middle">Tấn công cảnh báo</text>
    <text x="835" y="258" font-size="12" fill="#0F172A" text-anchor="middle">(Telegraph nhấp nháy đỏ)</text>
  </g>

  <!-- UC13: Rơi hạt EXP & Vật phẩm -->
  <g filter="url(#shadow)">
    <ellipse cx="945" cy="380" rx="98" ry="30" fill="#FFFFFF" stroke="#EA580C" stroke-width="1.8"/>
    <text x="945" y="377" font-size="12" fill="#0F172A" text-anchor="middle">Rơi hạt kinh nghiệm (EXP)</text>
    <text x="945" y="393" font-size="12" fill="#0F172A" text-anchor="middle">&amp; Dược phẩm / Trang bị</text>
  </g>

  <!-- UC14: Phong tỏa toa tàu & Boss Bar -->
  <g filter="url(#shadow)">
    <ellipse cx="1020" cy="620" rx="95" ry="30" fill="#FFFFFF" stroke="#D97706" stroke-width="1.8"/>
    <text x="1020" y="617" font-size="12" fill="#0F172A" text-anchor="middle">Phong tỏa toa tàu &amp;</text>
    <text x="1020" y="633" font-size="12" fill="#0F172A" text-anchor="middle">Hiển thị Boss Health Bar</text>
  </g>

  <!-- UC15: Chiêu thức AoE & Mưa đạn (Có Extension Points) -->
  <g filter="url(#shadow)">
    <ellipse cx="1020" cy="735" rx="108" ry="45" fill="#FFFFFF" stroke="#D97706" stroke-width="2"/>
    <text x="1020" y="718" font-size="12" font-weight="bold" fill="#0F172A" text-anchor="middle">Thi triển chiêu thức AoE &amp; Đạn</text>
    <line x1="925" y1="728" x2="1115" y2="728" stroke="#D97706" stroke-width="1" stroke-dasharray="3,2"/>
    <text x="1020" y="742" font-size="10" font-style="italic" fill="#64748B" text-anchor="middle">extension points:</text>
    <text x="1020" y="756" font-size="10" fill="#B45309" text-anchor="middle">Máu Boss &le; 50% / Gọi viện binh</text>
  </g>

  <!-- UC16: Cuồng nộ (Enrage) -->
  <g filter="url(#shadow)">
    <ellipse cx="735" cy="735" rx="90" ry="30" fill="#FFFFFF" stroke="#D97706" stroke-width="1.8"/>
    <text x="735" y="732" font-size="12" fill="#0F172A" text-anchor="middle">Kích hoạt trạng thái</text>
    <text x="735" y="748" font-size="12" fill="#0F172A" text-anchor="middle">Cuồng nộ (Enrage Phase)</text>
  </g>

  <!-- UC17: Triệu hồi quái đệ -->
  <g filter="url(#shadow)">
    <ellipse cx="735" cy="835" rx="95" ry="30" fill="#FFFFFF" stroke="#D97706" stroke-width="1.8"/>
    <text x="735" y="832" font-size="12" fill="#0F172A" text-anchor="middle">Triệu hồi quái nhỏ trợ chiến</text>
    <text x="735" y="848" font-size="12" fill="#0F172A" text-anchor="middle">(Summon Minion Adds)</text>
  </g>

  <!-- UC18: Mở khóa toa & Rương Hoàng Kim -->
  <g filter="url(#shadow)">
    <ellipse cx="1020" cy="880" rx="105" ry="32" fill="#FFFFFF" stroke="#D97706" stroke-width="2"/>
    <text x="1020" y="877" font-size="12" font-weight="bold" fill="#0F172A" text-anchor="middle">Mở khóa toa tiếp theo &amp;</text>
    <text x="1020" y="893" font-size="12" font-weight="bold" fill="#0F172A" text-anchor="middle">Trao thưởng Rương Hoàng Kim</text>
  </g>

  <!-- ================= ACTOR ASSOCIATIONS (SOLID LINES) ================= -->
  <!-- Player -> Use cases -->
  <line x1="125" y1="460" x2="285" y2="145" stroke="#4338CA" stroke-width="1.6"/>
  <line x1="135" y1="475" x2="285" y2="230" stroke="#4338CA" stroke-width="1.6"/>
  <line x1="140" y1="490" x2="520" y2="235" stroke="#4338CA" stroke-width="1.6"/>
  <line x1="140" y1="505" x2="280" y2="350" stroke="#4338CA" stroke-width="1.6"/>
  <line x1="140" y1="520" x2="285" y2="485" stroke="#4338CA" stroke-width="1.6"/>
  <line x1="135" y1="540" x2="288" y2="595" stroke="#4338CA" stroke-width="1.6"/>

  <!-- Quái nhỏ -> Use cases -->
  <line x1="1310" y1="210" x2="1115" y2="150" stroke="#EA580C" stroke-width="1.6"/>
  <line x1="1310" y1="230" x2="1112" y2="245" stroke="#EA580C" stroke-width="1.6"/>
  <line x1="1310" y1="250" x2="927" y2="250" stroke="#EA580C" stroke-width="1.6"/>
  <line x1="1310" y1="270" x2="1040" y2="370" stroke="#EA580C" stroke-width="1.6"/>

  <!-- Boss -> Use cases -->
  <line x1="1310" y1="710" x2="1115" y2="630" stroke="#D97706" stroke-width="1.6"/>
  <line x1="1310" y1="735" x2="1128" y2="735" stroke="#D97706" stroke-width="1.6"/>
  <line x1="1310" y1="765" x2="1120" y2="870" stroke="#D97706" stroke-width="1.6"/>

  <!-- ================= RELATIONSHIPS (<<include>> and <<extend>>) ================= -->
  <!-- 1. Combat <<include>> Move/Dash -->
  <line x1="517" y1="225" x2="483" y2="225" stroke="#0284C7" stroke-width="1.6" stroke-dasharray="5,4" marker-end="url(#arrow-include)"/>
  <text x="500" y="215" font-size="11" font-weight="bold" fill="#0284C7" text-anchor="middle">&lt;&lt;include&gt;&gt;</text>

  <!-- 2. Potion <<extend>> Combat -->
  <line x1="615" y1="165" x2="615" y2="187" stroke="#0284C7" stroke-width="1.6" stroke-dasharray="5,4" marker-end="url(#arrow-include)"/>
  <text x="662" y="180" font-size="11" font-weight="bold" fill="#0284C7" text-anchor="middle">&lt;&lt;extend&gt;&gt;</text>

  <!-- 3. Fuse <<extend>> Inventory -->
  <line x1="533" y1="350" x2="488" y2="350" stroke="#0284C7" stroke-width="1.6" stroke-dasharray="5,4" marker-end="url(#arrow-include)"/>
  <text x="508" y="340" font-size="11" font-weight="bold" fill="#0284C7" text-anchor="middle">&lt;&lt;extend&gt;&gt;</text>

  <!-- 4. EXP <<include>> Select Perk -->
  <line x1="475" y1="485" x2="525" y2="485" stroke="#0284C7" stroke-width="1.6" stroke-dasharray="5,4" marker-end="url(#arrow-include)"/>
  <text x="502" y="475" font-size="11" font-weight="bold" fill="#0284C7" text-anchor="middle">&lt;&lt;include&gt;&gt;</text>

  <!-- 5. Drop <<include>> EXP -->
  <line x1="847" y1="385" x2="475" y2="480" stroke="#EA580C" stroke-width="1.6" stroke-dasharray="5,4" marker-end="url(#arrow-include-orange)"/>
  <text x="660" y="420" font-size="11" font-weight="bold" fill="#EA580C" text-anchor="middle">&lt;&lt;include&gt;&gt;</text>

  <!-- 6. Telegraph attack interacts with Combat -->
  <line x1="743" y1="240" x2="721" y2="235" stroke="#EA580C" stroke-width="1.6" stroke-dasharray="5,4" marker-end="url(#arrow-include-orange)"/>
  <text x="732" y="222" font-size="11" font-weight="bold" fill="#EA580C" text-anchor="middle">&lt;&lt;include&gt;&gt;</text>

  <!-- 7. Enrage <<extend>> Boss AoE Skill -->
  <line x1="825" y1="735" x2="904" y2="735" stroke="#D97706" stroke-width="1.6" stroke-dasharray="5,4" marker-end="url(#arrow-extend-gold)"/>
  <text x="865" y="725" font-size="11" font-weight="bold" fill="#D97706" text-anchor="middle">&lt;&lt;extend&gt;&gt;</text>

  <!-- 8. Summon Adds <<extend>> Boss AoE Skill -->
  <line x1="830" y1="830" x2="930" y2="775" stroke="#D97706" stroke-width="1.6" stroke-dasharray="5,4" marker-end="url(#arrow-extend-gold)"/>
  <text x="888" y="815" font-size="11" font-weight="bold" fill="#D97706" text-anchor="middle">&lt;&lt;extend&gt;&gt;</text>

  <!-- 9. Boss Reward <<include>> Interact Chest -->
  <line x1="915" y1="875" x2="472" y2="620" stroke="#D97706" stroke-width="1.6" stroke-dasharray="5,4" marker-end="url(#arrow-extend-gold)"/>
  <text x="690" y="700" font-size="11" font-weight="bold" fill="#D97706" text-anchor="middle">&lt;&lt;include&gt;&gt;</text>

  <!-- Caption Underneath -->
  <text x="720" y="995" font-size="15" font-style="italic" font-weight="bold" fill="#1E293B" text-anchor="middle">Hình 2.1. Sơ đồ use case Tổng quát</text>
</svg>`;
}

// Write files
const outputDir = path.resolve(__dirname, '..', 'docs');
if (!fs.existsSync(outputDir)) {
  fs.mkdirSync(outputDir, { recursive: true });
}

const drawioPath = path.join(outputDir, 'so_do_usecase_tong_quat.drawio');
const svgPath = path.join(outputDir, 'so_do_usecase_tong_quat.svg');

fs.writeFileSync(drawioPath, generateDrawioXML(), 'utf8');
fs.writeFileSync(svgPath, generateSVG(), 'utf8');

console.log('Successfully generated:');
console.log('1. Draw.io file: ' + drawioPath);
console.log('2. SVG diagram: ' + svgPath);
