namespace RPMViewer.Services;
public static class WebAppearance
{
 public const string DarkScrollbars="""
 (()=>{const apply=()=>{if(!document.documentElement||document.getElementById('rpm-scroll-style'))return;const style=document.createElement('style');style.id='rpm-scroll-style';style.textContent=':root{color-scheme:dark!important;scrollbar-width:thin;scrollbar-color:#51515d #101014!important}::-webkit-scrollbar{width:9px!important;height:9px!important;background:#101014!important}::-webkit-scrollbar-thumb{background:#51515d!important;border:2px solid #101014!important;border-radius:8px!important}::-webkit-scrollbar-thumb:hover{background:#858594!important}::-webkit-scrollbar-corner{background:#101014!important}';document.documentElement.appendChild(style)};apply();document.addEventListener('DOMContentLoaded',apply,{once:true})})();
 """;
}
