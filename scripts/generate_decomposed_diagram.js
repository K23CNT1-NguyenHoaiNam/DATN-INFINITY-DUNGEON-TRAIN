const fs = require('fs');
const path = require('path');

// Subsystem Decomposition Diagram (Phân rã chức năng Chiến đấu, Trang bị & Nâng cấp)
function generateDecomposedDrawio() {
  return `<?xml version="1.0" encoding="UTF-8"?>
<mxfile host="app.diagrams.net" modified="${new Date().toISOString()}" agent="Antigravity" version="21.0.0" type="device">
  <diagram id="decomposed-usecase" name="Biểu đồ Use Case Phân rã Chức năng">
    <mxGraphModel dx="1600" dy="1000" grid="1" gridSize="10" guides="1" tooltips="1" connect="1" arrows="1" fold="1" page="1" pageScale="1" pageWidth="1600" pageHeight="1100" math="0" shadow="0">
      <root>
        <mxCell id="0" />
        <mxCell id="1" parent="0" />

        <!-- System Box: Phân hệ Chiến đấu & Nâng cấp Nhân vật -->
        <mxCell id="sys_combat" value="Phân hệ Tác chiến, Lên cấp &amp; Dung hợp Trang bị" style="swimlane;whiteSpace=wrap;html=1;startSize=32;horizontal=1;containerType=tree;fillColor=#F0F9FF;strokeColor=#0284C7;strokeWidth=2;fontSize=14;fontStyle=1;fontColor=#0369A1;align=center;" vertex="1" parent="1">
          <mxGeometry x="240" y="50" width="980" height="880" as="geometry" />
        </mxCell>

        <!-- ACTOR: Người chơi (Left) -->
        <mxCell id="act_p" value="Người chơi&#xa;(Player)" style="shape=umlActor;verticalLabelPosition=bottom;verticalAlign=top;html=1;outlineConnect=0;fillColor=#E0E7FF;strokeColor=#4338CA;strokeWidth=2;fontSize=13;fontStyle=1;fontColor=#312E81;" vertex="1" parent="1">
          <mxGeometry x="70" y="420" width="60" height="100" as="geometry" />
        </mxCell>

        <!-- ACTOR: Kẻ địch AI (Right) -->
        <mxCell id="act_e" value="Kẻ địch&#xa;(Enemy AI)" style="shape=umlActor;verticalLabelPosition=bottom;verticalAlign=top;html=1;outlineConnect=0;fillColor=#FEE2E2;strokeColor=#DC2626;strokeWidth=2;fontSize=13;fontStyle=1;fontColor=#991B1B;" vertex="1" parent="1">
          <mxGeometry x="1330" y="420" width="60" height="100" as="geometry" />
        </mxCell>

        <!-- UC-03: Tấn công & Kỹ năng (Base / Anchor Use Case with Extension Point) -->
        <mxCell id="uc_combat" value="&lt;b&gt;UC-03: Tấn công &amp;amp; Thi triển kỹ năng vũ khí&lt;/b&gt;&lt;hr style=&quot;margin:2px 0;border-top:1px dashed #0284C7;&quot;/&gt;&lt;small&gt;&lt;i&gt;extension points:&lt;/i&gt;&lt;br/&gt;Thiếu Mana / Hết đạn&lt;br/&gt;Máu nguy cấp (&amp;le; 25%)&lt;/small&gt;" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=2;fontSize=12;fontStyle=0;fontColor=#0F172A;align=center;" vertex="1" parent="sys_combat">
          <mxGeometry x="40" y="80" width="230" height="90" as="geometry" />
        </mxCell>

        <!-- UC-03a: Ngắm bắn 360 độ -->
        <mxCell id="uc_aim" value="Ngắm bắn 360 độ&#xa;theo con trỏ chuột" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=1.5;fontSize=11;fontColor=#0F172A;" vertex="1" parent="sys_combat">
          <mxGeometry x="370" y="50" width="160" height="50" as="geometry" />
        </mxCell>

        <!-- UC-03b: Bắn đạn / Chém cận chiến (Object Pool) -->
        <mxCell id="uc_bullet" value="Khởi tạo đạn đạo &amp;&#xa;Áp dụng sát thương" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=1.5;fontSize=11;fontColor=#0F172A;" vertex="1" parent="sys_combat">
          <mxGeometry x="370" y="120" width="160" height="50" as="geometry" />
        </mxCell>

        <!-- UC-08: Hồi máu khẩn cấp (Extend from Combat) -->
        <mxCell id="uc_pot" value="UC-08: Dùng dược phẩm&#xa;hồi phục khẩn cấp" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=1.5;fontSize=11;fontColor=#0F172A;" vertex="1" parent="sys_combat">
          <mxGeometry x="370" y="200" width="160" height="50" as="geometry" />
        </mxCell>

        <!-- UC-04: Quản lý hành trang & Trang bị -->
        <mxCell id="uc_inv" value="&lt;b&gt;UC-04: Quản lý hành trang &amp;amp; Trang bị&lt;/b&gt;&lt;hr style=&quot;margin:2px 0;border-top:1px dashed #0284C7;&quot;/&gt;&lt;small&gt;&lt;i&gt;extension points:&lt;/i&gt;&lt;br/&gt;Đủ 3 món cùng phẩm cấp&lt;/small&gt;" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=2;fontSize=12;fontStyle=0;fontColor=#0F172A;align=center;" vertex="1" parent="sys_combat">
          <mxGeometry x="40" y="320" width="230" height="85" as="geometry" />
        </mxCell>

        <!-- UC-04a: Thay đổi 4 ô trang bị -->
        <mxCell id="uc_equip" value="Thay đổi trang bị trên người&#xa;(Nón, Giáp, Găng, Giày)" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=1.5;fontSize=11;fontColor=#0F172A;" vertex="1" parent="sys_combat">
          <mxGeometry x="370" y="290" width="170" height="50" as="geometry" />
        </mxCell>

        <!-- UC-05: Dung hợp nâng cấp trang bị (Extend from Inventory) -->
        <mxCell id="uc_fuse" value="&lt;b&gt;UC-05: Dung hợp nâng cấp&lt;/b&gt;&#xa;trang bị (Lò rèn 3 món)" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FEF3C7;strokeColor=#D97706;strokeWidth=2;fontSize=12;fontColor=#92400E;" vertex="1" parent="sys_combat">
          <mxGeometry x="370" y="370" width="180" height="60" as="geometry" />
        </mxCell>

        <!-- UC-06: Thu thập EXP & Lên cấp -->
        <mxCell id="uc_exp" value="&lt;b&gt;UC-06: Thu thập điểm EXP &amp;amp; Lên cấp&lt;/b&gt;" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#0284C7;strokeWidth=2;fontSize=12;fontColor=#0F172A;" vertex="1" parent="sys_combat">
          <mxGeometry x="40" y="520" width="230" height="70" as="geometry" />
        </mxCell>

        <!-- UC-07: Chọn 3 thẻ nâng cấp Roguelike (Include into EXP Level-up) -->
        <mxCell id="uc_perk" value="&lt;b&gt;UC-07: Lựa chọn 1 trong 3&lt;/b&gt;&#xa;thẻ nâng cấp (Perks)" style="ellipse;whiteSpace=wrap;html=1;fillColor=#ECFDF5;strokeColor=#059669;strokeWidth=2;fontSize=12;fontColor=#065F46;" vertex="1" parent="sys_combat">
          <mxGeometry x="370" y="525" width="180" height="60" as="geometry" />
        </mxCell>

        <!-- UC-12: Kẻ địch - Tấn công cảnh báo (Telegraph) -->
        <mxCell id="uc_telegraph" value="&lt;b&gt;UC-12: Tấn công cảnh báo&lt;/b&gt;&#xa;(Telegraph nhấp nháy đỏ 0.35s)" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFF7ED;strokeColor=#EA580C;strokeWidth=2;fontSize=12;fontColor=#9A3412;" vertex="1" parent="sys_combat">
          <mxGeometry x="700" y="150" width="220" height="70" as="geometry" />
        </mxCell>

        <!-- UC-11: Quái nhỏ - Dò đường & Truy đuổi (AI Pathfinding) -->
        <mxCell id="uc_pathfind" value="UC-11: Dò đường &amp; Truy đuổi&#xa;(A* Pathfinding quanh vật cản)" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#EA580C;strokeWidth=1.5;fontSize=11;fontColor=#0F172A;" vertex="1" parent="sys_combat">
          <mxGeometry x="710" y="60" width="190" height="55" as="geometry" />
        </mxCell>

        <!-- UC-15: Boss - Thi triển chiêu thức AoE & Mưa đạn -->
        <mxCell id="uc_boss_skill" value="&lt;b&gt;UC-15: Thi triển chiêu thức AoE &amp;amp; Mưa đạn&lt;/b&gt;&lt;hr style=&quot;margin:2px 0;border-top:1px dashed #DC2626;&quot;/&gt;&lt;small&gt;&lt;i&gt;extension points:&lt;/i&gt;&lt;br/&gt;Máu Boss &amp;le; 50% (Cuồng nộ)&lt;/small&gt;" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FEF2F2;strokeColor=#DC2626;strokeWidth=2;fontSize=12;fontColor=#991B1B;align=center;" vertex="1" parent="sys_combat">
          <mxGeometry x="690" y="440" width="240" height="90" as="geometry" />
        </mxCell>

        <!-- UC-16: Boss - Kích hoạt Cuồng nộ (Extend from Boss AoE) -->
        <mxCell id="uc_enrage" value="&lt;b&gt;UC-16: Kích hoạt trạng thái&lt;/b&gt;&#xa;Cuồng nộ (Enrage Phase)" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#DC2626;strokeWidth=1.5;fontSize=12;fontColor=#0F172A;" vertex="1" parent="sys_combat">
          <mxGeometry x="720" y="600" width="190" height="60" as="geometry" />
        </mxCell>

        <!-- UC-18: Boss - Trao thưởng Rương Hoàng Kim khi bị hạ gục -->
        <mxCell id="uc_boss_reward" value="UC-18: Mở khóa toa &amp; Trao thưởng&#xa;Rương Hoàng Kim (Legendary Loot)" style="ellipse;whiteSpace=wrap;html=1;fillColor=#FFFFFF;strokeColor=#DC2626;strokeWidth=1.5;fontSize=11;fontColor=#0F172A;" vertex="1" parent="sys_combat">
          <mxGeometry x="710" y="730" width="210" height="60" as="geometry" />
        </mxCell>

        <!-- ================= ASSOCIATIONS ================= -->
        <!-- Player Associations -->
        <mxCell id="edge_p_comb" style="endArrow=none;html=1;strokeColor=#4338CA;strokeWidth=1.8;" edge="1" parent="1" source="act_p" target="uc_combat">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>
        <mxCell id="edge_p_inv" style="endArrow=none;html=1;strokeColor=#4338CA;strokeWidth=1.8;" edge="1" parent="1" source="act_p" target="uc_inv">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>
        <mxCell id="edge_p_exp" style="endArrow=none;html=1;strokeColor=#4338CA;strokeWidth=1.8;" edge="1" parent="1" source="act_p" target="uc_exp">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- Enemy Associations -->
        <mxCell id="edge_e_tel" style="endArrow=none;html=1;strokeColor=#DC2626;strokeWidth=1.8;" edge="1" parent="1" source="act_e" target="uc_telegraph">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>
        <mxCell id="edge_e_boss" style="endArrow=none;html=1;strokeColor=#DC2626;strokeWidth=1.8;" edge="1" parent="1" source="act_e" target="uc_boss_skill">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>
        <mxCell id="edge_e_rew" style="endArrow=none;html=1;strokeColor=#DC2626;strokeWidth=1.8;" edge="1" parent="1" source="act_e" target="uc_boss_reward">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- ================= INCLUDES & EXTENDS ================= -->
        <!-- 1. Combat <<include>> Aim -->
        <mxCell id="inc_aim" value="&amp;lt;&amp;lt;include&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#0284C7;strokeWidth=1.5;endFill=0;fontSize=11;fontColor=#0369A1;" edge="1" parent="sys_combat" source="uc_combat" target="uc_aim">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- 2. Combat <<include>> Bullet -->
        <mxCell id="inc_bullet" value="&amp;lt;&amp;lt;include&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#0284C7;strokeWidth=1.5;endFill=0;fontSize=11;fontColor=#0369A1;" edge="1" parent="sys_combat" source="uc_combat" target="uc_bullet">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- 3. Potion <<extend>> Combat -->
        <mxCell id="ext_pot" value="&amp;lt;&amp;lt;extend&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#0284C7;strokeWidth=1.5;endFill=0;fontSize=11;fontColor=#0369A1;" edge="1" parent="sys_combat" source="uc_pot" target="uc_combat">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- 4. Inventory <<include>> Equip -->
        <mxCell id="inc_equip" value="&amp;lt;&amp;lt;include&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#0284C7;strokeWidth=1.5;endFill=0;fontSize=11;fontColor=#0369A1;" edge="1" parent="sys_combat" source="uc_inv" target="uc_equip">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- 5. Fuse <<extend>> Inventory -->
        <mxCell id="ext_fuse" value="&amp;lt;&amp;lt;extend&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#D97706;strokeWidth=1.5;endFill=0;fontSize=11;fontColor=#92400E;" edge="1" parent="sys_combat" source="uc_fuse" target="uc_inv">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- 6. EXP <<include>> Perk -->
        <mxCell id="inc_perk" value="&amp;lt;&amp;lt;include&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#059669;strokeWidth=1.5;endFill=0;fontSize=11;fontColor=#065F46;" edge="1" parent="sys_combat" source="uc_exp" target="uc_perk">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- 7. Telegraph <<include>> Pathfinding -->
        <mxCell id="inc_path" value="&amp;lt;&amp;lt;include&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#EA580C;strokeWidth=1.5;endFill=0;fontSize=11;fontColor=#9A3412;" edge="1" parent="sys_combat" source="uc_telegraph" target="uc_pathfind">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

        <!-- 8. Enrage <<extend>> Boss Skill -->
        <mxCell id="ext_enrage" value="&amp;lt;&amp;lt;extend&amp;gt;&amp;gt;" style="endArrow=open;dashed=1;html=1;strokeColor=#DC2626;strokeWidth=1.5;endFill=0;fontSize=11;fontColor=#991B1B;" edge="1" parent="sys_combat" source="uc_enrage" target="uc_boss_skill">
          <mxGeometry relative="1" as="geometry" />
        </mxCell>

      </root>
    </mxGraphModel>
  </diagram>
</mxfile>`;
}

// Generate SVG Diagram for high clarity render
function generateDecomposedSVG() {
  return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1480 1020" width="100%" height="100%" style="background-color: #ffffff; font-family: 'Segoe UI', Arial, sans-serif;">
  <defs>
    <marker id="arr-blue" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">
      <path d="M 0 1 L 9 5 L 0 9" fill="none" stroke="#0284C7" stroke-width="1.8"/>
    </marker>
    <marker id="arr-amber" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">
      <path d="M 0 1 L 9 5 L 0 9" fill="none" stroke="#D97706" stroke-width="1.8"/>
    </marker>
    <marker id="arr-emerald" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">
      <path d="M 0 1 L 9 5 L 0 9" fill="none" stroke="#059669" stroke-width="1.8"/>
    </marker>
    <marker id="arr-red" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">
      <path d="M 0 1 L 9 5 L 0 9" fill="none" stroke="#DC2626" stroke-width="1.8"/>
    </marker>
    <marker id="arr-orange" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">
      <path d="M 0 1 L 9 5 L 0 9" fill="none" stroke="#EA580C" stroke-width="1.8"/>
    </marker>
    <filter id="shadow" x="-5%" y="-5%" width="110%" height="110%">
      <feDropShadow dx="2" dy="3" stdDeviation="3" flood-opacity="0.12"/>
    </filter>
  </defs>

  <!-- Title -->
  <text x="740" y="32" font-size="20" font-weight="bold" fill="#0F172A" text-anchor="middle">BIỂU ĐỒ USE CASE PHÂN RÃ CÁC CHỨC NĂNG CỐT LÕI</text>

  <!-- System Boundary -->
  <rect x="220" y="55" width="1020" height="910" rx="8" fill="#F0F9FF" stroke="#0284C7" stroke-width="2.5" filter="url(#shadow)"/>
  <rect x="220" y="55" width="1020" height="36" rx="8" fill="#BAE6FD" stroke="#0284C7" stroke-width="1"/>
  <text x="730" y="80" font-size="16" font-weight="bold" fill="#0369A1" text-anchor="middle">Phân hệ Tác chiến, Lên cấp &amp; Dung hợp Trang bị</text>

  <!-- ================= ACTORS ================= -->
  <!-- Player (Left) -->
  <g transform="translate(60, 430)">
    <circle cx="45" cy="22" r="16" fill="#E0E7FF" stroke="#4338CA" stroke-width="2.5"/>
    <line x1="45" y1="38" x2="45" y2="78" stroke="#4338CA" stroke-width="2.5"/>
    <line x1="15" y1="52" x2="75" y2="52" stroke="#4338CA" stroke-width="2.5"/>
    <line x1="45" y1="78" x2="25" y2="115" stroke="#4338CA" stroke-width="2.5"/>
    <line x1="45" y1="78" x2="65" y2="115" stroke="#4338CA" stroke-width="2.5"/>
    <text x="45" y="140" font-size="14" font-weight="bold" fill="#312E81" text-anchor="middle">Người chơi</text>
    <text x="45" y="158" font-size="12" fill="#4338CA" text-anchor="middle">(Player)</text>
  </g>

  <!-- Enemy AI (Right) -->
  <g transform="translate(1320, 430)">
    <circle cx="45" cy="22" r="16" fill="#FEE2E2" stroke="#DC2626" stroke-width="2.5"/>
    <line x1="45" y1="38" x2="45" y2="78" stroke="#DC2626" stroke-width="2.5"/>
    <line x1="15" y1="52" x2="75" y2="52" stroke="#DC2626" stroke-width="2.5"/>
    <line x1="45" y1="78" x2="25" y2="115" stroke="#DC2626" stroke-width="2.5"/>
    <line x1="45" y1="78" x2="65" y2="115" stroke="#DC2626" stroke-width="2.5"/>
    <text x="45" y="140" font-size="14" font-weight="bold" fill="#991B1B" text-anchor="middle">Kẻ địch</text>
    <text x="45" y="158" font-size="12" fill="#DC2626" text-anchor="middle">(Enemy AI)</text>
  </g>

  <!-- ================= USE CASES ================= -->
  <!-- UC-03: Tấn công & Kỹ năng (with Extension Points) -->
  <g filter="url(#shadow)">
    <ellipse cx="380" cy="180" rx="125" ry="46" fill="#FFFFFF" stroke="#0284C7" stroke-width="2.2"/>
    <text x="380" y="166" font-size="12" font-weight="bold" fill="#0F172A" text-anchor="middle">UC-03: Tấn công &amp; Kỹ năng vũ khí</text>
    <line x1="280" y1="176" x2="480" y2="176" stroke="#0284C7" stroke-width="1" stroke-dasharray="3,2"/>
    <text x="380" y="190" font-size="10" font-style="italic" fill="#64748B" text-anchor="middle">extension points:</text>
    <text x="380" y="204" font-size="10" fill="#0369A1" text-anchor="middle">Thiếu Mana / Máu nguy cấp (&le;25%)</text>
  </g>

  <!-- Sub UC: Aim 360 -->
  <g filter="url(#shadow)">
    <ellipse cx="680" cy="135" rx="88" ry="26" fill="#FFFFFF" stroke="#0284C7" stroke-width="1.6"/>
    <text x="680" y="132" font-size="11" fill="#0F172A" text-anchor="middle">Ngắm bắn 360 độ</text>
    <text x="680" y="146" font-size="11" fill="#0F172A" text-anchor="middle">theo con trỏ chuột</text>
  </g>

  <!-- Sub UC: Projectile & Hit -->
  <g filter="url(#shadow)">
    <ellipse cx="680" cy="200" rx="88" ry="26" fill="#FFFFFF" stroke="#0284C7" stroke-width="1.6"/>
    <text x="680" y="197" font-size="11" fill="#0F172A" text-anchor="middle">Khởi tạo đạn đạo &amp;</text>
    <text x="680" y="211" font-size="11" fill="#0F172A" text-anchor="middle">Áp dụng sát thương</text>
  </g>

  <!-- UC-08: Dùng dược phẩm (Extend to Combat) -->
  <g filter="url(#shadow)">
    <ellipse cx="680" cy="270" rx="92" ry="26" fill="#FFFFFF" stroke="#0284C7" stroke-width="1.6"/>
    <text x="680" y="267" font-size="11" font-weight="bold" fill="#0F172A" text-anchor="middle">UC-08: Dùng dược phẩm</text>
    <text x="680" y="281" font-size="11" fill="#0F172A" text-anchor="middle">hồi phục khẩn cấp</text>
  </g>

  <!-- UC-04: Quản lý hành trang & Trang bị (with Extension Point) -->
  <g filter="url(#shadow)">
    <ellipse cx="380" cy="400" rx="125" ry="46" fill="#FFFFFF" stroke="#0284C7" stroke-width="2.2"/>
    <text x="380" y="386" font-size="12" font-weight="bold" fill="#0F172A" text-anchor="middle">UC-04: Quản lý hành trang &amp; Đồ</text>
    <line x1="280" y1="396" x2="480" y2="396" stroke="#0284C7" stroke-width="1" stroke-dasharray="3,2"/>
    <text x="380" y="410" font-size="10" font-style="italic" fill="#64748B" text-anchor="middle">extension points:</text>
    <text x="380" y="424" font-size="10" fill="#0369A1" text-anchor="middle">Đủ 3 món cùng phẩm cấp</text>
  </g>

  <!-- Sub UC: Thay 4 ô trang bị -->
  <g filter="url(#shadow)">
    <ellipse cx="680" cy="360" rx="92" ry="26" fill="#FFFFFF" stroke="#0284C7" stroke-width="1.6"/>
    <text x="680" y="357" font-size="11" fill="#0F172A" text-anchor="middle">Thay đổi 4 ô trang bị</text>
    <text x="680" y="371" font-size="11" fill="#0F172A" text-anchor="middle">(Nón, Giáp, Găng, Giày)</text>
  </g>

  <!-- UC-05: Dung hợp nâng cấp (Extend to Inventory) -->
  <g filter="url(#shadow)">
    <ellipse cx="680" cy="435" rx="98" ry="30" fill="#FEF3C7" stroke="#D97706" stroke-width="2"/>
    <text x="680" y="430" font-size="11" font-weight="bold" fill="#92400E" text-anchor="middle">UC-05: Dung hợp nâng cấp</text>
    <text x="680" y="445" font-size="11" fill="#92400E" text-anchor="middle">trang bị (Lò rèn 3 món)</text>
  </g>

  <!-- UC-06: Thu thập EXP & Lên cấp -->
  <g filter="url(#shadow)">
    <ellipse cx="380" cy="580" rx="125" ry="36" fill="#FFFFFF" stroke="#0284C7" stroke-width="2.2"/>
    <text x="380" y="577" font-size="12" font-weight="bold" fill="#0F172A" text-anchor="middle">UC-06: Thu thập EXP &amp; Lên cấp</text>
    <text x="380" y="593" font-size="11" fill="#0F172A" text-anchor="middle">nhân vật trong trận</text>
  </g>

  <!-- UC-07: Lựa chọn 3 thẻ Perks (Include from EXP) -->
  <g filter="url(#shadow)">
    <ellipse cx="680" cy="580" rx="98" ry="30" fill="#ECFDF5" stroke="#059669" stroke-width="2"/>
    <text x="680" y="575" font-size="11" font-weight="bold" fill="#065F46" text-anchor="middle">UC-07: Lựa chọn 1 trong 3</text>
    <text x="680" y="591" font-size="11" fill="#065F46" text-anchor="middle">thẻ nâng cấp (Perks)</text>
  </g>

  <!-- UC-12: Quái nhỏ - Tấn công cảnh báo (Telegraph) -->
  <g filter="url(#shadow)">
    <ellipse cx="1060" cy="220" rx="115" ry="36" fill="#FFF7ED" stroke="#EA580C" stroke-width="2"/>
    <text x="1060" y="215" font-size="12" font-weight="bold" fill="#9A3412" text-anchor="middle">UC-12: Tấn công cảnh báo</text>
    <text x="1060" y="231" font-size="11" fill="#9A3412" text-anchor="middle">(Telegraph nhấp nháy đỏ 0.35s)</text>
  </g>

  <!-- Sub UC: Pathfinding quái -->
  <g filter="url(#shadow)">
    <ellipse cx="1060" cy="115" rx="100" ry="26" fill="#FFFFFF" stroke="#EA580C" stroke-width="1.6"/>
    <text x="1060" y="112" font-size="11" fill="#0F172A" text-anchor="middle">UC-11: Dò đường &amp; Truy đuổi</text>
    <text x="1060" y="126" font-size="11" fill="#0F172A" text-anchor="middle">(AI Pathfinding)</text>
  </g>

  <!-- UC-15: Boss AoE Skill (with Extension Points) -->
  <g filter="url(#shadow)">
    <ellipse cx="1060" cy="460" rx="125" ry="46" fill="#FEF2F2" stroke="#DC2626" stroke-width="2.2"/>
    <text x="1060" y="446" font-size="12" font-weight="bold" fill="#991B1B" text-anchor="middle">UC-15: Boss thi triển chiêu AoE</text>
    <line x1="960" y1="456" x2="1160" y2="456" stroke="#DC2626" stroke-width="1" stroke-dasharray="3,2"/>
    <text x="1060" y="470" font-size="10" font-style="italic" fill="#64748B" text-anchor="middle">extension points:</text>
    <text x="1060" y="484" font-size="10" fill="#991B1B" text-anchor="middle">Máu Boss &le; 50% (Cuồng nộ)</text>
  </g>

  <!-- UC-16: Boss Cuồng nộ (Extend to Boss AoE) -->
  <g filter="url(#shadow)">
    <ellipse cx="1060" cy="580" rx="100" ry="28" fill="#FFFFFF" stroke="#DC2626" stroke-width="1.8"/>
    <text x="1060" y="576" font-size="11" font-weight="bold" fill="#0F172A" text-anchor="middle">UC-16: Kích hoạt trạng thái</text>
    <text x="1060" y="591" font-size="11" fill="#0F172A" text-anchor="middle">Cuồng nộ (Enrage Phase)</text>
  </g>

  <!-- UC-18: Trao thưởng Boss -->
  <g filter="url(#shadow)">
    <ellipse cx="1060" cy="690" rx="108" ry="30" fill="#FFFFFF" stroke="#DC2626" stroke-width="1.6"/>
    <text x="1060" y="686" font-size="11" font-weight="bold" fill="#0F172A" text-anchor="middle">UC-18: Mở khóa toa &amp; Trao thưởng</text>
    <text x="1060" y="701" font-size="11" fill="#0F172A" text-anchor="middle">Rương Hoàng Kim (Legendary Loot)</text>
  </g>

  <!-- ================= ASSOCIATIONS (SOLID LINES) ================= -->
  <!-- Player -> Use cases -->
  <line x1="125" y1="460" x2="280" y2="195" stroke="#4338CA" stroke-width="1.8"/>
  <line x1="135" y1="480" x2="270" y2="400" stroke="#4338CA" stroke-width="1.8"/>
  <line x1="125" y1="500" x2="275" y2="570" stroke="#4338CA" stroke-width="1.8"/>

  <!-- Enemy -> Use cases -->
  <line x1="1320" y1="460" x2="1170" y2="235" stroke="#DC2626" stroke-width="1.8"/>
  <line x1="1320" y1="480" x2="1185" y2="460" stroke="#DC2626" stroke-width="1.8"/>
  <line x1="1320" y1="510" x2="1165" y2="680" stroke="#DC2626" stroke-width="1.8"/>

  <!-- ================= INCLUDES & EXTENDS ================= -->
  <!-- Combat -> Aim (include) -->
  <line x1="490" y1="165" x2="590" y2="145" stroke="#0284C7" stroke-width="1.6" stroke-dasharray="5,4" marker-end="url(#arr-blue)"/>
  <text x="545" y="145" font-size="10" font-weight="bold" fill="#0284C7">&lt;&lt;include&gt;&gt;</text>

  <!-- Combat -> Bullet (include) -->
  <line x1="503" y1="185" x2="590" y2="195" stroke="#0284C7" stroke-width="1.6" stroke-dasharray="5,4" marker-end="url(#arr-blue)"/>
  <text x="545" y="185" font-size="10" font-weight="bold" fill="#0284C7">&lt;&lt;include&gt;&gt;</text>

  <!-- Potion -> Combat (extend) -->
  <line x1="600" y1="250" x2="480" y2="215" stroke="#0284C7" stroke-width="1.6" stroke-dasharray="5,4" marker-end="url(#arr-blue)"/>
  <text x="545" y="240" font-size="10" font-weight="bold" fill="#0284C7">&lt;&lt;extend&gt;&gt;</text>

  <!-- Inventory -> Equip (include) -->
  <line x1="495" y1="385" x2="588" y2="370" stroke="#0284C7" stroke-width="1.6" stroke-dasharray="5,4" marker-end="url(#arr-blue)"/>
  <text x="545" y="370" font-size="10" font-weight="bold" fill="#0284C7">&lt;&lt;include&gt;&gt;</text>

  <!-- Fuse -> Inventory (extend) -->
  <line x1="585" y1="425" x2="495" y2="415" stroke="#D97706" stroke-width="1.6" stroke-dasharray="5,4" marker-end="url(#arr-amber)"/>
  <text x="545" y="415" font-size="10" font-weight="bold" fill="#D97706">&lt;&lt;extend&gt;&gt;</text>

  <!-- EXP -> Perks (include) -->
  <line x1="505" y1="580" x2="580" y2="580" stroke="#059669" stroke-width="1.6" stroke-dasharray="5,4" marker-end="url(#arr-emerald)"/>
  <text x="545" y="572" font-size="10" font-weight="bold" fill="#059669">&lt;&lt;include&gt;&gt;</text>

  <!-- Telegraph -> Pathfind (include) -->
  <line x1="1060" y1="184" x2="1060" y2="143" stroke="#EA580C" stroke-width="1.6" stroke-dasharray="5,4" marker-end="url(#arr-orange)"/>
  <text x="1115" y="165" font-size="10" font-weight="bold" fill="#EA580C">&lt;&lt;include&gt;&gt;</text>

  <!-- Enrage -> Boss Skill (extend) -->
  <line x1="1060" y1="552" x2="1060" y2="508" stroke="#DC2626" stroke-width="1.6" stroke-dasharray="5,4" marker-end="url(#arr-red)"/>
  <text x="1115" y="535" font-size="10" font-weight="bold" fill="#DC2626">&lt;&lt;extend&gt;&gt;</text>

  <!-- Caption Underneath -->
  <text x="730" y="995" font-size="15" font-style="italic" font-weight="bold" fill="#1E293B" text-anchor="middle">Hình 2.2. Sơ đồ use case phân rã các chức năng cốt lõi hệ thống</text>
</svg>`;
}

const docsDir = path.resolve(__dirname, '..', 'docs');
const drawioPath = path.join(docsDir, 'so_do_usecase_phan_ra.drawio');
const svgPath = path.join(docsDir, 'so_do_usecase_phan_ra.svg');

fs.writeFileSync(drawioPath, generateDecomposedDrawio(), 'utf8');
fs.writeFileSync(svgPath, generateDecomposedSVG(), 'utf8');

console.log('Generated decomposed diagram files successfully!');
