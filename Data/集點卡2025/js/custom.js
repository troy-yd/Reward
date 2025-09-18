/*--------------------------------------
js
--------------------------------------*/

$(document).ready(function () {
    (function(){
      const form = document.getElementById('stampCard');
      const inputs = Array.from(document.querySelectorAll('.stamp input'));
      const labels = inputs.map(i => i.nextElementSibling);
      const progressText = document.getElementById('progressText');
      const redeemBtn = document.getElementById('redeemBtn');
      const live = document.getElementById('liveRegion');
      const remainderNote = document.getElementById('remainderNote');
      const expireBadge = document.getElementById('expireBadge');
      const expireTop = document.getElementById('expireTop');

      const fields = {
        name: document.querySelector('[data-field="name"]'),
        id: document.querySelector('[data-field="id"]'),
        expire: document.querySelector('[data-field="expire"]'),
        spent: document.querySelector('[data-field="spent"]')
      };

      inputs.forEach((i, idx)=>{ i.dataset.index = String(idx+1) });

      const pad = n => String(n).padStart(2,'0');
      const todayStr = ()=>{ const d=new Date(); return d.getFullYear()+ '-' + pad(d.getMonth()+1) + '-' + pad(d.getDate()); };

      function parseDate(str){
        if(!str) return null;
        str = str.trim();
        let m = str.match(/^(\d{4})[\/-](\d{1,2})[\/-](\d{1,2})$/);
        if(m){ return new Date(Number(m[1]), Number(m[2])-1, Number(m[3])); }
        m = str.match(/^(\d{2,3})[\/-](\d{1,2})[\/-](\d{1,2})$/);
        if(m){ const year = Number(m[1]) + 1911; return new Date(year, Number(m[2])-1, Number(m[3])); }
        return null;
      }

      function daysLeft(target){
        const t = parseDate(target);
        if(!t) return null;
        const today = new Date();
        today.setHours(0,0,0,0); t.setHours(0,0,0,0);
        const diff = Math.round((t - today) / 86400000);
        return diff;
      }

      function updateExpireDisplays(){
        const dl = daysLeft(fields.expire.textContent);
        let msg;
        if(dl === null){ msg = '本卡有效期限尚未設定'; }
        else if(dl < 0){ msg = `本卡已到期 ${Math.abs(dl)} 天`; }
        else { msg = `本卡有效期限剩餘 ${dl} 天`; }
        if(expireBadge) expireBadge.textContent = msg;
        if(expireTop) expireTop.textContent = msg;
      }

      function updateProgress(){
        const count = inputs.filter(i=>i.checked).length;
        progressText.textContent = `已集 ${count} / 10`;
        redeemBtn.disabled = count !== 10;
      }

      function getSpent(){
        const val = fields.spent.textContent.replace(/[^\d]/g,'');
        return Number(val || 0);
      }

      function updateRemainder(){
        const amt = getSpent();
        const allowed = Math.min(10, Math.floor(amt/100));
        const mod = amt % 100;
        const need = allowed >= 10 ? 0 : (mod === 0 ? 100 : 100 - mod);
        const nextN = Math.min(10, allowed + 1);
        remainderNote.textContent = allowed >= 10 ? '已達 10 點，可兌換。' : `還差 ${need} 元可拿到第 ${nextN} 點。`;
      }

      function syncStampsToSpent(){
        const amt = getSpent();
        const allowed = Math.min(10, Math.floor(amt/100));
        inputs.forEach((input, idx)=>{
          const label = input.nextElementSibling;
          if(idx < allowed){
            if(!input.checked){ input.checked = true; if(!label.getAttribute('data-date')){ label.setAttribute('data-date', todayStr()); } }
          } else {
            if(input.checked){ input.checked = false; }
            label.setAttribute('data-date','');
          }
        });
        updateProgress();
      }

      function announce(msg){ live.textContent = ''; setTimeout(()=>{ live.textContent = msg }, 20) }
      function reject(input){ const label = input.nextElementSibling; label.classList.remove('shake'); void label.offsetWidth; label.classList.add('shake'); }

      inputs.forEach(input=>{
        input.addEventListener('click', (e)=>{
          const index = Number(input.dataset.index);
          const checkedCount = inputs.filter(i=>i.checked).length;
          const willCheck = !input.checked;
          if(willCheck && index !== checkedCount + 1){ e.preventDefault(); reject(input); announce(`請依序蓋章，目前可蓋第 ${checkedCount+1} 點`); }
          else if(!willCheck && index !== checkedCount){ e.preventDefault(); reject(input); announce(`僅能取消最後一枚（第 ${checkedCount} 點）`); }
        });

        input.addEventListener('change', ()=>{
          const label = input.nextElementSibling;
          if(input.checked){ if(!label.getAttribute('data-date')){ label.setAttribute('data-date', todayStr()); } }
          else { label.setAttribute('data-date',''); }
          updateProgress();
        });
      });

      redeemBtn.addEventListener('click', ()=>{
        if(redeemBtn.disabled) return;
        const name = fields.name.textContent.trim() || '會員';
        const id = fields.id.textContent.trim();
        alert(`恭喜 ${name}${id?`（${id}）`:''} 集滿 10 點！\n請出示此卡給櫃台兌換。`);
      });

      ['input','blur','keyup'].forEach(evt=>{
        fields.expire.addEventListener(evt, updateExpireDisplays);
        fields.spent.addEventListener(evt, ()=>{ updateRemainder(); syncStampsToSpent(); });
      });

      form.addEventListener('reset', ()=>{
        setTimeout(()=>{
          labels.forEach(l=> l.setAttribute('data-date',''));
          updateProgress();
          updateRemainder();
          announce('已清空所有蓋章');
        }, 0);
      });

      // init
      updateExpireDisplays();
      updateRemainder();
      syncStampsToSpent();
    })();

        });