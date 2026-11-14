const fs = require('fs');
const path = require('path');

function generateSequenceDrawio() {
  return `<?xml version="1.0" encoding="UTF-8"?>
<mxfile host="app.diagrams.net" modified="${new Date().toISOString()}" agent="Antigravity" version="21.0.0" type="device">
  <diagram id="seq-diagram" name="Sequence Diagram - Combat and LevelUp">
    <mxGraphModel dx="1600" dy="1000" grid="1" gridSize="10" guides="1" tooltips="1" connect="1" arrows="1" fold="1" page="1" pageScale="1" pageWidth="1600" pageHeight="1100" math="0" shadow="0">
      <root>
        <mxCell id="0" />
        <mxCell id="1" parent="0" />

        <!-- Title -->
        <mxCell id="title" value="BIỂU ĐỒ TUẦN TỰ (SEQUENCE DIAGRAM): LUỒNG TÁC CHIẾN &amp; THI TRIỂN KỸ NĂNG VŨ KHÍ (UC_01)" style="text;html=1;strokeColor=none;fillColor=none;align=center;verticalAlign=middle;whiteSpace=wrap;rounded=0;fontSize=15;fontStyle=1;fontColor=#0F172A;" vertex="1" parent="1">
          <mxGeometry x="250" y="20" width="900" height="30" as="geometry" />
        </mxCell>

        <!-- LIFELINES -->
        <!-- 1. Player Actor -->
        <mxCell id="ll_player" value="Người chơi&#xa;(Player)" style="shape=umlLifeline;perimeter=lifelinePerimeter;whiteSpace=wrap;html=1;container=1;collapsible=0;recursiveResize=0;outlineConnect=0;fillColor=#E0E7FF;strokeColor=#4338CA;strokeWidth=2;fontStyle=1;fontColor=#312E81;size=40;" vertex="1" parent="1">
          <mxGeometry x="80" y="70" width="100" height="740" as="geometry" />
        </mxCell>

        <!-- 2. PlayerController2D -->
        <mxCell id="ll_pc" value=":PlayerController2D" style="shape=umlLifeline;perimeter=lifelinePerimeter;whiteSpace=wrap;html=1;container=1;collapsible=0;recursiveResize=0;outlineConnect=0;fillColor=#E0F2FE;strokeColor=#0284C7;strokeWidth=2;fontStyle=1;fontColor=#0369A1;size=40;" vertex="1" parent="1">
          <mxGeometry x="260" y="70" width="140" height="740" as="geometry" />
        </mxCell>

        <!-- 3. WeaponDatabase / WeaponInstance -->
        <mxCell id="ll_wpn" value=":WeaponDatabase" style="shape=umlLifeline;perimeter=lifelinePerimeter;whiteSpace=wrap;html=1;container=1;collapsible=0;recursiveResize=0;outlineConnect=0;fillColor=#E0F2FE;strokeColor=#0284C7;strokeWidth=2;fontStyle=1;fontColor=#0369A1;size=40;" vertex="1" parent="1">
          <mxGeometry x="460" y="70" width="130" height="740" as="geometry" />
        </mxCell>

        <!-- 4. Projectile2D / ObjectPool -->
        <mxCell id="ll_proj" value=":Projectile2D&#xa;(ObjectPool)" style="shape=umlLifeline;perimeter=lifelinePerimeter;whiteSpace=wrap;html=1;container=1;collapsible=0;recursiveResize=0;outlineConnect=0;fillColor=#E0F2FE;strokeColor=#0284C7;strokeWidth=2;fontStyle=1;fontColor=#0369A1;size=40;" vertex="1" parent="1">
          <mxGeometry x="650" y="70" width="120" height="740" as="geometry" />
        </mxCell>

        <!-- 5. EnemyController2D -->
        <mxCell id="ll_enemy" value=":EnemyController2D" style="shape=umlLifeline;perimeter=lifelinePerimeter;whiteSpace=wrap;html=1;container=1;collapsible=0;recursiveResize=0;outlineConnect=0;fillColor=#FEE2E2;strokeColor=#DC2626;strokeWidth=2;fontStyle=1;fontColor=#991B1B;size=40;" vertex="1" parent="1">
          <mxGeometry x="830" y="70" width="130" height="740" as="geometry" />
        </mxCell>

        <!-- 6. DamageCalculator -->
        <mxCell id="ll_calc" value=":DamageCalculator" style="shape=umlLifeline;perimeter=lifelinePerimeter;whiteSpace=wrap;html=1;container=1;collapsible=0;recursiveResize=0;outlineConnect=0;fillColor=#FEF3C7;strokeColor=#D97706;strokeWidth=2;fontStyle=1;fontColor=#92400E;size=40;" vertex="1" parent="1">
          <mxGeometry x="1020" y="70" width="130" height="740" as="geometry" />
        </mxCell>

        <!-- 7. FloatingText / HUDManager -->
        <mxCell id="ll_hud" value=":HUDManager" style="shape=umlLifeline;perimeter=lifelinePerimeter;whiteSpace=wrap;html=1;container=1;collapsible=0;recursiveResize=0;outlineConnect=0;fillColor=#ECFDF5;strokeColor=#059669;strokeWidth=2;fontStyle=1;fontColor=#065F46;size=40;" vertex="1" parent="1">
          <mxGeometry x="1210" y="70" width="110" height="740" as="geometry" />
        </mxCell>

        <!-- MESSAGES -->
        <!-- 1. Player aims -->
        <mxCell id="msg1" value="1: Di chuyển chuột (Aim 360°)" style="html=1;verticalAlign=bottom;endArrow=block;strokeColor=#4338CA;strokeWidth=1.5;fontSize=11;" edge="1" parent="1" source="ll_player" target="ll_pc">
          <mxGeometry relative="1" as="geometry">
            <mxPoint y="130" as="offset" />
            <Array as="points">
              <mxPoint x="200" y="140" />
            </Array>
          </mxGeometry>
        </mxCell>

        <!-- 2. UpdateRotation -->
        <mxCell id="msg2" value="2: UpdateAimRotation(mousePos)" style="html=1;verticalAlign=bottom;endArrow=block;strokeColor=#0284C7;strokeWidth=1.5;fontSize=11;" edge="1" parent="1" source="ll_pc" target="ll_pc">
          <mxGeometry relative="1" as="geometry">
            <Array as="points">
              <mxPoint x="380" y="160" />
              <mxPoint x="380" y="180" />
            </Array>
            <mxPoint x="335" y="160" as="sourcePoint" />
            <mxPoint x="335" y="180" as="targetPoint" />
          </mxGeometry>
        </mxCell>

        <!-- 3. Player clicks attack -->
        <mxCell id="msg3" value="3: Nhấp chuột trái (Attack)" style="html=1;verticalAlign=bottom;endArrow=block;strokeColor=#4338CA;strokeWidth=1.5;fontSize=11;" edge="1" parent="1" source="ll_player" target="ll_pc">
          <mxGeometry relative="1" as="geometry">
            <Array as="points">
              <mxPoint x="200" y="210" />
            </Array>
          </mxGeometry>
        </mxCell>

        <!-- 4. CanAttack check -->
        <mxCell id="msg4" value="4: CheckAttackCooldown()" style="html=1;verticalAlign=bottom;endArrow=block;strokeColor=#0284C7;strokeWidth=1.5;fontSize=11;" edge="1" parent="1" source="ll_pc" target="ll_wpn">
          <mxGeometry relative="1" as="geometry">
            <Array as="points">
              <mxPoint x="400" y="230" />
            </Array>
          </mxGeometry>
        </mxCell>

        <!-- 5. Return canAttack -->
        <mxCell id="msg5" value="5: return true (Ready)" style="html=1;verticalAlign=bottom;endArrow=open;dashed=1;strokeColor=#0284C7;strokeWidth=1.5;fontSize=11;" edge="1" parent="1" source="ll_wpn" target="ll_pc">
          <mxGeometry relative="1" as="geometry">
            <Array as="points">
              <mxPoint x="400" y="250" />
            </Array>
          </mxGeometry>
        </mxCell>

        <!-- 6. Spawn Projectile from Pool -->
        <mxCell id="msg6" value="6: SpawnProjectile(origin, dir, stats)" style="html=1;verticalAlign=bottom;endArrow=block;strokeColor=#0284C7;strokeWidth=1.5;fontSize=11;" edge="1" parent="1" source="ll_pc" target="ll_proj">
          <mxGeometry relative="1" as="geometry">
            <Array as="points">
              <mxPoint x="500" y="280" />
            </Array>
          </mxGeometry>
        </mxCell>

        <!-- 7. Projectile activates -->
        <mxCell id="msg7" value="7: Initialize(speed, pierce, element)" style="html=1;verticalAlign=bottom;endArrow=block;strokeColor=#0284C7;strokeWidth=1.5;fontSize=11;" edge="1" parent="1" source="ll_proj" target="ll_proj">
          <mxGeometry relative="1" as="geometry">
            <Array as="points">
              <mxPoint x="760" y="300" />
              <mxPoint x="760" y="320" />
            </Array>
            <mxPoint x="715" y="300" as="sourcePoint" />
            <mxPoint x="715" y="320" as="targetPoint" />
          </mxGeometry>
        </mxCell>

        <!-- 8. Projectile hits enemy -->
        <mxCell id="msg8" value="8: OnTriggerEnter2D(hitCollider)" style="html=1;verticalAlign=bottom;endArrow=block;strokeColor=#DC2626;strokeWidth=1.5;fontSize=11;" edge="1" parent="1" source="ll_proj" target="ll_enemy">
          <mxGeometry relative="1" as="geometry">
            <Array as="points">
              <mxPoint x="780" y="350" />
            </Array>
          </mxGeometry>
        </mxCell>

        <!-- 9. Enemy calls DamageCalculator -->
        <mxCell id="msg9" value="9: CalculateDamage(baseAtk, def, element)" style="html=1;verticalAlign=bottom;endArrow=block;strokeColor=#D97706;strokeWidth=1.5;fontSize=11;" edge="1" parent="1" source="ll_enemy" target="ll_calc">
          <mxGeometry relative="1" as="geometry">
            <Array as="points">
              <mxPoint x="980" y="375" />
            </Array>
          </mxGeometry>
        </mxCell>

        <!-- 10. Damage calculated return -->
        <mxCell id="msg10" value="10: return finalDamage, isCrit" style="html=1;verticalAlign=bottom;endArrow=open;dashed=1;strokeColor=#D97706;strokeWidth=1.5;fontSize=11;" edge="1" parent="1" source="ll_calc" target="ll_enemy">
          <mxGeometry relative="1" as="geometry">
            <Array as="points">
              <mxPoint x="980" y="400" />
            </Array>
          </mxGeometry>
        </mxCell>

        <!-- 11. Enemy applies damage -->
        <mxCell id="msg11" value="11: ApplyDamage(dmg), TriggerHitFlash()" style="html=1;verticalAlign=bottom;endArrow=block;strokeColor=#DC2626;strokeWidth=1.5;fontSize=11;" edge="1" parent="1" source="ll_enemy" target="ll_enemy">
          <mxGeometry relative="1" as="geometry">
            <Array as="points">
              <mxPoint x="945" y="420" />
              <mxPoint x="945" y="440" />
            </Array>
            <mxPoint x="900" y="420" as="sourcePoint" />
            <mxPoint x="900" y="440" as="targetPoint" />
          </mxGeometry>
        </mxCell>

        <!-- 12. Display Floating Text & Update HP -->
        <mxCell id="msg12" value="12: ShowFloatingDamage(dmg, isCrit, pos)" style="html=1;verticalAlign=bottom;endArrow=block;strokeColor=#059669;strokeWidth=1.5;fontSize=11;" edge="1" parent="1" source="ll_enemy" target="ll_hud">
          <mxGeometry relative="1" as="geometry">
            <Array as="points">
              <mxPoint x="1050" y="465" />
            </Array>
          </mxGeometry>
        </mxCell>

        <!-- 13. Recycle projectile -->
        <mxCell id="msg13" value="13: RecycleToPool()" style="html=1;verticalAlign=bottom;endArrow=block;strokeColor=#0284C7;strokeWidth=1.5;fontSize=11;" edge="1" parent="1" source="ll_enemy" target="ll_proj">
          <mxGeometry relative="1" as="geometry">
            <Array as="points">
              <mxPoint x="780" y="495" />
            </Array>
          </mxGeometry>
        </mxCell>

        <!-- ALT FRAGMENT: Skill Execution (Right Click / Key Q) -->
        <mxCell id="alt_box" value="alt: [Thi triển kỹ năng vũ khí đặc biệt]" style="shape=umlFrame;whiteSpace=wrap;html=1;width=240;height=25;fillColor=none;strokeColor=#4338CA;strokeWidth=1.5;fontSize=11;fontStyle=1;fontColor=#4338CA;" vertex="1" parent="1">
          <mxGeometry x="60" y="525" width="1280" height="240" as="geometry" />
        </mxCell>

        <!-- 14. Player right clicks -->
        <mxCell id="msg14" value="14: Nhấn Chuột phải (Cast Skill)" style="html=1;verticalAlign=bottom;endArrow=block;strokeColor=#4338CA;strokeWidth=1.5;fontSize=11;" edge="1" parent="1" source="ll_player" target="ll_pc">
          <mxGeometry relative="1" as="geometry">
            <Array as="points">
              <mxPoint x="200" y="565" />
            </Array>
          </mxGeometry>
        </mxCell>

        <!-- 15. Check Mana -->
        <mxCell id="msg15" value="15: CheckMana(manaCost)" style="html=1;verticalAlign=bottom;endArrow=block;strokeColor=#0284C7;strokeWidth=1.5;fontSize=11;" edge="1" parent="1" source="ll_pc" target="ll_pc">
          <mxGeometry relative="1" as="geometry">
            <Array as="points">
              <mxPoint x="380" y="585" />
              <mxPoint x="380" y="605" />
            </Array>
            <mxPoint x="335" y="585" as="sourcePoint" />
            <mxPoint x="335" y="605" as="targetPoint" />
          </mxGeometry>
        </mxCell>

        <!-- 16. Deduct Mana -->
        <mxCell id="msg16" value="16: DeductMana(manaCost), UpdateManaBar()" style="html=1;verticalAlign=bottom;endArrow=block;strokeColor=#059669;strokeWidth=1.5;fontSize=11;" edge="1" parent="1" source="ll_pc" target="ll_hud">
          <mxGeometry relative="1" as="geometry">
            <Array as="points">
              <mxPoint x="750" y="630" />
            </Array>
          </mxGeometry>
        </mxCell>

        <!-- 17. Execute AoE Skill -->
        <mxCell id="msg17" value="17: TriggerSkillEffect(AoE / Nova / Tornado)" style="html=1;verticalAlign=bottom;endArrow=block;strokeColor=#DC2626;strokeWidth=1.5;fontSize=11;" edge="1" parent="1" source="ll_pc" target="ll_enemy">
          <mxGeometry relative="1" as="geometry">
            <Array as="points">
              <mxPoint x="600" y="665" />
            </Array>
          </mxGeometry>
        </mxCell>

        <!-- 18. Screen feedback -->
        <mxCell id="msg18" value="18: TriggerScreenShake(), PlaySkillVFX()" style="html=1;verticalAlign=bottom;endArrow=open;dashed=1;strokeColor=#059669;strokeWidth=1.5;fontSize=11;" edge="1" parent="1" source="ll_enemy" target="ll_player">
          <mxGeometry relative="1" as="geometry">
            <Array as="points">
              <mxPoint x="500" y="700" />
            </Array>
          </mxGeometry>
        </mxCell>

      </root>
    </mxGraphModel>
  </diagram>
</mxfile>`;
}

function generateSequenceSVG() {
  return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 1480 920" width="100%" height="100%" style="background-color: #ffffff; font-family: 'Segoe UI', Arial, sans-serif;">
  <defs>
    <marker id="arr-solid-blue" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="6" markerHeight="6" orient="auto-start-reverse">
      <path d="M 0 1 L 9 5 L 0 9 z" fill="#0284C7"/>
    </marker>
    <marker id="arr-solid-purple" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="6" markerHeight="6" orient="auto-start-reverse">
      <path d="M 0 1 L 9 5 L 0 9 z" fill="#4338CA"/>
    </marker>
    <marker id="arr-solid-red" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="6" markerHeight="6" orient="auto-start-reverse">
      <path d="M 0 1 L 9 5 L 0 9 z" fill="#DC2626"/>
    </marker>
    <marker id="arr-solid-amber" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="6" markerHeight="6" orient="auto-start-reverse">
      <path d="M 0 1 L 9 5 L 0 9 z" fill="#D97706"/>
    </marker>
    <marker id="arr-solid-green" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="6" markerHeight="6" orient="auto-start-reverse">
      <path d="M 0 1 L 9 5 L 0 9 z" fill="#059669"/>
    </marker>
    <marker id="arr-open-dash" viewBox="0 0 10 10" refX="9" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">
      <path d="M 0 1 L 9 5 L 0 9" fill="none" stroke="#64748B" stroke-width="1.8"/>
    </marker>
    <filter id="shadow" x="-5%" y="-5%" width="110%" height="110%">
      <feDropShadow dx="2" dy="2" stdDeviation="2" flood-opacity="0.1"/>
    </filter>
  </defs>

  <!-- Title Top -->
  <text x="740" y="32" font-size="18" font-weight="bold" fill="#0F172A" text-anchor="middle">BIỂU ĐỒ TUẦN TỰ (SEQUENCE DIAGRAM): LUỒNG TÁC CHIẾN &amp; THI TRIỂN KỸ NĂNG VŨ KHÍ (UC_01)</text>

  <!-- ================= LIFELINE HEADERS ================= -->
  <!-- 1. Player -->
  <rect x="60" y="55" width="120" height="40" rx="6" fill="#E0E7FF" stroke="#4338CA" stroke-width="2" filter="url(#shadow)"/>
  <text x="120" y="80" font-size="12" font-weight="bold" fill="#312E81" text-anchor="middle">Người chơi (Player)</text>
  <line x1="120" y1="95" x2="120" y2="860" stroke="#4338CA" stroke-width="1.5" stroke-dasharray="4,4"/>

  <!-- 2. PlayerController2D -->
  <rect x="250" y="55" width="145" height="40" rx="6" fill="#E0F2FE" stroke="#0284C7" stroke-width="2" filter="url(#shadow)"/>
  <text x="322" y="80" font-size="12" font-weight="bold" fill="#0369A1" text-anchor="middle">:PlayerController2D</text>
  <line x1="322" y1="95" x2="322" y2="860" stroke="#0284C7" stroke-width="1.5" stroke-dasharray="4,4"/>

  <!-- 3. WeaponDatabase -->
  <rect x="450" y="55" width="135" height="40" rx="6" fill="#E0F2FE" stroke="#0284C7" stroke-width="2" filter="url(#shadow)"/>
  <text x="517" y="80" font-size="12" font-weight="bold" fill="#0369A1" text-anchor="middle">:WeaponDatabase</text>
  <line x1="517" y1="95" x2="517" y2="860" stroke="#0284C7" stroke-width="1.5" stroke-dasharray="4,4"/>

  <!-- 4. Projectile2D / ObjectPool -->
  <rect x="640" y="55" width="135" height="40" rx="6" fill="#E0F2FE" stroke="#0284C7" stroke-width="2" filter="url(#shadow)"/>
  <text x="707" y="74" font-size="11.5" font-weight="bold" fill="#0369A1" text-anchor="middle">:Projectile2D</text>
  <text x="707" y="88" font-size="10.5" fill="#0369A1" text-anchor="middle">(ObjectPool)</text>
  <line x1="707" y1="95" x2="707" y2="860" stroke="#0284C7" stroke-width="1.5" stroke-dasharray="4,4"/>

  <!-- 5. EnemyController2D -->
  <rect x="830" y="55" width="145" height="40" rx="6" fill="#FEE2E2" stroke="#DC2626" stroke-width="2" filter="url(#shadow)"/>
  <text x="902" y="80" font-size="12" font-weight="bold" fill="#991B1B" text-anchor="middle">:EnemyController2D</text>
  <line x1="902" y1="95" x2="902" y2="860" stroke="#DC2626" stroke-width="1.5" stroke-dasharray="4,4"/>

  <!-- 6. DamageCalculator -->
  <rect x="1030" y="55" width="140" height="40" rx="6" fill="#FEF3C7" stroke="#D97706" stroke-width="2" filter="url(#shadow)"/>
  <text x="1100" y="80" font-size="12" font-weight="bold" fill="#92400E" text-anchor="middle">:DamageCalculator</text>
  <line x1="1100" y1="95" x2="1100" y2="860" stroke="#D97706" stroke-width="1.5" stroke-dasharray="4,4"/>

  <!-- 7. HUDManager -->
  <rect x="1230" y="55" width="130" height="40" rx="6" fill="#ECFDF5" stroke="#059669" stroke-width="2" filter="url(#shadow)"/>
  <text x="1295" y="80" font-size="12" font-weight="bold" fill="#065F46" text-anchor="middle">:HUDManager</text>
  <line x1="1295" y1="95" x2="1295" y2="860" stroke="#059669" stroke-width="1.5" stroke-dasharray="4,4"/>

  <!-- ================= MESSAGES ================= -->
  <!-- 1. Player -> PC (Aim 360) -->
  <line x1="120" y1="130" x2="318" y2="130" stroke="#4338CA" stroke-width="1.8" marker-end="url(#arr-solid-purple)"/>
  <text x="215" y="122" font-size="11" font-weight="bold" fill="#312E81" text-anchor="middle">1: Di chuyển chuột (Aim 360°)</text>

  <!-- 2. PC self-call (Rotate) -->
  <path d="M 322 145 L 355 145 L 355 165 L 325 165" fill="none" stroke="#0284C7" stroke-width="1.8" marker-end="url(#arr-solid-blue)"/>
  <text x="445" y="158" font-size="10.5" fill="#0369A1">2: UpdateAimRotation(mousePos)</text>

  <!-- 3. Player -> PC (Attack) -->
  <line x1="120" y1="195" x2="318" y2="195" stroke="#4338CA" stroke-width="1.8" marker-end="url(#arr-solid-purple)"/>
  <text x="215" y="187" font-size="11" font-weight="bold" fill="#312E81" text-anchor="middle">3: Nhấp chuột trái (Attack)</text>

  <!-- 4. PC -> Wpn (CanAttack) -->
  <line x1="322" y1="220" x2="513" y2="220" stroke="#0284C7" stroke-width="1.8" marker-end="url(#arr-solid-blue)"/>
  <text x="415" y="212" font-size="11" fill="#0369A1" text-anchor="middle">4: CheckAttackCooldown()</text>

  <!-- 5. Wpn -> PC (Return True) -->
  <line x1="517" y1="245" x2="326" y2="245" stroke="#64748B" stroke-width="1.5" stroke-dasharray="4,3" marker-end="url(#arr-open-dash)"/>
  <text x="415" y="238" font-size="10.5" font-style="italic" fill="#475569" text-anchor="middle">5: return true (Ready)</text>

  <!-- 6. PC -> Proj (Spawn) -->
  <line x1="322" y1="275" x2="703" y2="275" stroke="#0284C7" stroke-width="1.8" marker-end="url(#arr-solid-blue)"/>
  <text x="515" y="267" font-size="11" font-weight="bold" fill="#0369A1" text-anchor="middle">6: SpawnProjectile(origin, dir, stats)</text>

  <!-- 7. Proj self-call (Init) -->
  <path d="M 707 290 L 740 290 L 740 310 L 710 310" fill="none" stroke="#0284C7" stroke-width="1.8" marker-end="url(#arr-solid-blue)"/>
  <text x="825" y="303" font-size="10.5" fill="#0369A1">7: Initialize(speed, pierce, element)</text>

  <!-- 8. Proj -> Enemy (Hit Trigger) -->
  <line x1="707" y1="340" x2="898" y2="340" stroke="#DC2626" stroke-width="1.8" marker-end="url(#arr-solid-red)"/>
  <text x="800" y="332" font-size="11" font-weight="bold" fill="#991B1B" text-anchor="middle">8: OnTriggerEnter2D(hitCollider)</text>

  <!-- 9. Enemy -> Calc (Calculate Damage) -->
  <line x1="902" y1="370" x2="1096" y2="370" stroke="#D97706" stroke-width="1.8" marker-end="url(#arr-solid-amber)"/>
  <text x="1000" y="362" font-size="11" fill="#92400E" text-anchor="middle">9: CalculateDamage(baseAtk, def, elem)</text>

  <!-- 10. Calc -> Enemy (Return damage) -->
  <line x1="1100" y1="395" x2="906" y2="395" stroke="#64748B" stroke-width="1.5" stroke-dasharray="4,3" marker-end="url(#arr-open-dash)"/>
  <text x="1000" y="388" font-size="10.5" font-style="italic" fill="#475569" text-anchor="middle">10: return finalDamage, isCrit</text>

  <!-- 11. Enemy self-call (Take damage & flash) -->
  <path d="M 902 415 L 935 415 L 935 435 L 905 435" fill="none" stroke="#DC2626" stroke-width="1.8" marker-end="url(#arr-solid-red)"/>
  <text x="1025" y="428" font-size="10.5" fill="#991B1B">11: ApplyDamage(dmg), TriggerHitFlash()</text>

  <!-- 12. Enemy -> HUD (Show floating text) -->
  <line x1="902" y1="465" x2="1291" y2="465" stroke="#059669" stroke-width="1.8" marker-end="url(#arr-solid-green)"/>
  <text x="1090" y="457" font-size="11" font-weight="bold" fill="#065F46" text-anchor="middle">12: ShowFloatingDamage(dmg, isCrit, pos)</text>

  <!-- 13. Enemy -> Proj (Recycle) -->
  <line x1="902" y1="495" x2="711" y2="495" stroke="#0284C7" stroke-width="1.8" marker-end="url(#arr-solid-blue)"/>
  <text x="800" y="487" font-size="11" fill="#0369A1" text-anchor="middle">13: RecycleToPool()</text>

  <!-- ================= ALT FRAME: SKILL EXECUTION ================= -->
  <rect x="50" y="535" width="1330" height="270" rx="4" fill="#F8FAFC" fill-opacity="0.6" stroke="#4338CA" stroke-width="1.5" stroke-dasharray="6,4"/>
  <rect x="50" y="535" width="260" height="24" fill="#E0E7FF" stroke="#4338CA" stroke-width="1"/>
  <text x="180" y="551" font-size="11" font-weight="bold" fill="#312E81" text-anchor="middle">alt: [Thi triển kỹ năng vũ khí đặc biệt]</text>

  <!-- 14. Player -> PC (Right click) -->
  <line x1="120" y1="585" x2="318" y2="585" stroke="#4338CA" stroke-width="1.8" marker-end="url(#arr-solid-purple)"/>
  <text x="215" y="577" font-size="11" font-weight="bold" fill="#312E81" text-anchor="middle">14: Nhấn Chuột phải (Cast Skill)</text>

  <!-- 15. PC self-call (Check mana) -->
  <path d="M 322 600 L 355 600 L 355 620 L 325 620" fill="none" stroke="#0284C7" stroke-width="1.8" marker-end="url(#arr-solid-blue)"/>
  <text x="430" y="613" font-size="10.5" fill="#0369A1">15: CheckMana(manaCost)</text>

  <!-- 16. PC -> HUD (Deduct mana & update bar) -->
  <line x1="322" y1="645" x2="1291" y2="645" stroke="#059669" stroke-width="1.8" marker-end="url(#arr-solid-green)"/>
  <text x="800" y="637" font-size="11" font-weight="bold" fill="#065F46" text-anchor="middle">16: DeductMana(manaCost), UpdateManaBar()</text>

  <!-- 17. PC -> Enemy (AoE effect) -->
  <line x1="322" y1="685" x2="898" y2="685" stroke="#DC2626" stroke-width="1.8" marker-end="url(#arr-solid-red)"/>
  <text x="610" y="677" font-size="11" font-weight="bold" fill="#991B1B" text-anchor="middle">17: TriggerSkillEffect(AoE / Nova / Chain Lightning)</text>

  <!-- 18. Enemy -> Player (Screen feedback) -->
  <line x1="902" y1="730" x2="124" y2="730" stroke="#64748B" stroke-width="1.5" stroke-dasharray="4,3" marker-end="url(#arr-open-dash)"/>
  <text x="510" y="722" font-size="11" font-style="italic" fill="#475569" text-anchor="middle">18: TriggerScreenShake(), PlaySkillVFX() &amp; Sound</text>

  <!-- Caption Underneath -->
  <text x="740" y="895" font-size="14.5" font-style="italic" font-weight="bold" fill="#1E293B" text-anchor="middle">Hình 2.4. Biểu đồ tuần tự (Sequence Diagram) - Luồng Tác chiến và Thi triển kỹ năng vũ khí</text>
</svg>`;
}

const docsDir = path.resolve(__dirname, '..', 'docs');
const drawioPath = path.join(docsDir, 'so_do_tuan_tu_combat.drawio');
const svgPath = path.join(docsDir, 'so_do_tuan_tu_combat.svg');

fs.writeFileSync(drawioPath, generateSequenceDrawio(), 'utf8');
fs.writeFileSync(svgPath, generateSequenceSVG(), 'utf8');

console.log('Generated Sequence Diagram files successfully!');
