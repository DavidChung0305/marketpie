<script setup>
// 示範內容：之後有評論或回饋資料再改成讀 API
const voices = [
  {
    role: "逛市集的人",
    name: "小芸",
    initial: "芸",
    color: "#e4b398",
    quote:
      "以前都是滑到別人的限動才知道有市集。現在週四打開市集派，週末的行程就排好了。",
  },
  {
    role: "陶作攤主",
    name: "土裡土氣工作室",
    initial: "陶",
    color: "#d6bc93",
    quote:
      "第一次出攤很緊張，報名、審核到繳費都在同一個地方完成，終於可以把心力留給作品。",
  },
  {
    role: "市集主辦",
    name: "好日子生活提案",
    initial: "好",
    color: "#b9c4a6",
    quote:
      "招募攤商不用再對著試算表核對資料，報名文件一目了然，排攤位也輕鬆很多。",
  },
];
</script>

<template>
  <section
    class="voices bg-[#f7f3e9] [border-top:1px_solid_#ece6d8] [border-bottom:1px_solid_#ece6d8]"
  >
    <div class="wrap section">
      <div class="text-center mb-8 mobile:mb-6">
        <div
          class="eyebrow justify-center text-[9px] mb-[7px] mobile:text-[7px] mobile:tracking-[1.5px]"
        >
          WORDS FROM OUR NEIGHBORS
        </div>
        <h2 class="text-[27px] mb-0 tablet:text-[23px] mobile:text-[22px]">
          他們這樣說
        </h2>
      </div>
      <div
        class="grid grid-cols-3 gap-5 compact:gap-4 tablet:grid-cols-1 tablet:max-w-140 tablet:mx-auto mobile:gap-3.5"
      >
        <figure
          v-for="(v, i) in voices"
          :key="v.name"
          class="voice relative bg-[#fffdf8] [border:1px_solid_var(--line)] rounded-[7px] pt-8 pb-6 px-6.5 m-0"
          :style="{ '--tilt': ['-1deg', '0.6deg', '-0.4deg'][i] }"
        >
          <span
            class="absolute top-2 left-5 font-serif text-[54px] leading-none text-[#e3cfae]"
            aria-hidden="true"
            >“</span
          >
          <blockquote
            class="relative text-[13px] leading-[2] text-[#5d6152] m-0 mb-5"
          >
            {{ v.quote }}
          </blockquote>
          <figcaption class="flex items-center gap-3">
            <span
              class="w-9 h-9 rounded-full grid place-items-center font-serif text-[13px] [border:2px_solid_var(--cream)]"
              :style="{ background: v.color }"
              >{{ v.initial }}</span
            >
            <span>
              <b class="block text-[12px] font-medium text-ink">{{ v.name }}</b>
              <span class="text-[10px] text-[#9a917f] tracking-[1px]">{{
                v.role
              }}</span>
            </span>
          </figcaption>
        </figure>
      </div>
    </div>
  </section>
</template>

<style scoped>
/* 像貼在牆上的便條，稍微歪一點 */
.voice {
  transform: rotate(var(--tilt));
  box-shadow: 0 6px 18px #50401b08;
  transition: transform 0.25s;
}
.voice:hover {
  transform: rotate(0) translateY(-3px);
}
@media (max-width: 850px) {
  .voice {
    transform: none;
  }
}
@media (prefers-reduced-motion: reduce) {
  .voice {
    transition: none;
  }
}
</style>
