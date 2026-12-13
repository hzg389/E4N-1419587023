# Nostalgia_EM3 交接辅助（v1.61，2026-12-13 凌晨）

> **怎么用**：开新对话时，只把**这一个文件**和下面的「开场白」发给 Claude。
> 最新完整版的 8 份分卷（`Nostalgia_EM3_v1.61.zip.part01of08` … `part08of08` + `Join_Nostalgia_EM3_v1.61.cmd` / `.html`）
> 传到你的 GitHub 仓库 **hzg389/E4N-1419587023**（每份 7.5 MB，网页上「Add file → Upload files」就行），
> Claude 会自己用 `git clone` 拿下来拼好、解开，不用你在电脑上另外压缩任何东西。
> 玩过之后的 `Send_to_Claude_A.zip`（3_Play_With_Watch 自动打的日志包）照旧直接发。

## 开场白（整段复制）

```text
这是 Emergency 4「Project Nostalgia EM3」移植模组的继续工作，请直接开始，不要先问问题。
1. 先读我发的「Nostalgia_EM3 交接辅助」MD（就是这份），照里面的「给 Claude 的说明」做。
2. 完整版在我的公开 GitHub 仓库 hzg389/E4N-1419587023：用 git clone 读取（API、网页、WebFetch 会 403，这是正常的）。
   里面最新的是 Nostalgia_EM3_v1.61.zip.part01of08 … part08of08：按名字顺序 cat 拼起来，再读包里的
   Nostalgia_EM3\HANDOFF_FOR_CLAUDE.md（一页），照它开头的 Budget rules 省着用额度。
3. 如果我发了 Send_to_Claude_A.zip：先根据日志找原因，不要猜。
4. 本轮要解决的问题：（这里写你看到的问题）
规则：我不会写代码，只会双击 cmd 和发文件；每个文件不超过 8 MB；我只双击 1_Install_PlanA 安装，然后用
3_Play_With_Watch 玩；游戏是全屏的，不能要求我按键；回复用简短的中文；问问题只能用提问工具，不要在对话框里集中问；
改完要严格自查（先跑 preflight）再给我。
不要用：MCP、Claude Visualizer、JavaScript Visualizer、SVG、Matplotlib、Artifacts。需要资料时可以从 GitHub 获取。
```

---

## 给 Claude 的说明（English, for Claude）

- **Package**: `git clone --depth 1 https://github.com/hzg389/E4N-1419587023 gh`, then
  `cat gh/Nostalgia_EM3_v1.61.zip.part0*of08 > x.zip`, unzip with Python `zipfile.ZipFile(p, metadata_encoding='gbk')`
  into an empty folder. Read ONLY `Nostalgia_EM3/HANDOFF_FOR_CLAUDE.md` first; it explains `_claude_ptz/make_repo.sh`
  (unpacks payload.ptz ~3 min), `tools/get_pwsh.sh`, preflight and `tools/build_release.sh` (~25 min: start it in the
  background, never twice). If the owner only sent this MD and the repo has no newer parts, ask him (question tool) to
  upload the parts he got from Claude.
- **LA 2.1 reference** (scripts, prototypes): `git clone --filter=blob:none --no-checkout
  https://github.com/djchill1/Los_Angeles_Mod_v2.1_-_DJ /tmp/la21` and `git checkout HEAD -- <paths>` (never `git grep`
  over all blobs: it downloads everything and times out).
- **Reference mods on his GitHub** (study, own code only): `LA VINTAGE   PLP 1211.zip`, `SAARLANDS plp.zip`,
  `CAPE ISLAND MF 图标学习.zip`.
- **Scripts**: ASCII only (a Chinese comment once truncated a .script to 0 bytes: encode BEFORE opening for write).
  One short `if` per test, statements < 200 chars, no `% 0`, avoid names like `near`.
- **Owner**: Chinese, does not code, ADHD: short plain Chinese, kaomoji, show progress; questions ONLY via the question
  tool; files <= 8 MB each; he double-clicks 1_Install_PlanA then 3_Play_With_Watch (full screen, no key presses).

## 现在的状态（v1.61，都还没实测）

| 问题 | 做了什么 | 要你玩的时候看 |
| --- | --- | --- |
| EM3 LA 61-79 关闪退 | v1.60 的修复 + 找不到模型的 EM3 物体改用替身 | 用 3_Play_With_Watch 开 61、72（保护总统是 73） |
| 新人员 072-079 | 苏联民警/交警/Feldsher/消防员、潜水员×2、EMT-II×2 | 买人菜单、苏联车上坐的是不是他们 |
| 道具 | 毛毯、冬装、救生网、催泪弹、手压液压顶（第 3m 步自动找） | 跳垫、闪光弹、液压剪拿在手里的样子 |
| 第二涂装 208-231 | 24 辆单独的车 | 买车菜单 |
| 皮革包 / 白色急救包 | 以前一直找错文件夹，从没换上，已修 | 急救箱是不是皮革包 |
| 欧洲警笛 | 5 个被拉长/乱跳的修成均匀双音 | 德国车警笛 |
| 2CV / Moke | 可选医学生、医生、消防急救员、EMT-II | 能不能稳定重伤员 |
| 敞篷车图片 | 买车菜单里支起雨篷 | — |
| 还缺 | L 包（指挥车装备）没交回 | 不影响玩 |

## 交给 Gemini 的包（还没交回）

| 批次 | 包 | 内容 |
| --- | --- | --- |
| v13（全部已装） | C, D1-D3, E, G, H | NAW（Notarztwagen 7）、苏联车和人、潜水员、EMT 与 Paramedic 之间的急救员 |
| v14（已装，L 没交回） | I, J, K, L, M | 敞篷救护车保暖、救生网、60 年代催泪弹、指挥车装备、60 年代破拆工具 |
| v15（全部已装） | V1-V3, N1-N4 | 24 辆车第二涂装、W115/W123 Binz RTW、NEF、人员运输车 + 平衡方案、枪伤救护车（先调查） |

交回的 ZIP 原样传 GitHub，告诉 Claude 文件名。

---

# 新车与人员设定、现实原型对照

「真实照片」链接打开的是维基共享资源（Wikimedia Commons）对该原型的**照片搜索结果**，都是真实照片；
标「车型未定」的，Gemini v13 的 A 包正在帮忙选具体车型。

## 车辆（82 辆）

| 编号 | 游戏里的名字 | 部门 | 设定 | 现实原型 | 年代 | 真实照片 |
| --- | --- | --- | --- | --- | --- | --- |
| 104 | 1973 LAFD Station Wagon Rescue Ambulance | Ambulance | 消防局 RA 救护车（旅行车） | 1973 US full-size station wagon rescue ambulance（车型未定） | 1973 | [照片](https://commons.wikimedia.org/w/index.php?search=1973+station+wagon+ambulance&title=Special:MediaSearch&type=image) |
| 105 | 1970s Private Ambulance Wagon | Ambulance | 私营救护（Harbor / Crown 可换） | 1973 US full-size station wagon ambulance, private service（车型未定） | 1970s | [照片](https://commons.wikimedia.org/w/index.php?search=1973+station+wagon+ambulance&title=Special:MediaSearch&type=image) |
| 107 | GAZ-24-03 Volga Ambulance (USSR) | Ambulance | 苏联急救 03（1977 / 80 年代可换） | GAZ-24-03 Volga ambulance station wagon (USSR) | — | [照片](https://commons.wikimedia.org/w/index.php?search=GAZ-24-03+ambulance&title=Special:MediaSearch&type=image) |
| 108 | 1970s Fire Department Utility Wagon | Fire Department | 消防局后勤旅行车 | 1973 US full-size station wagon, fire utility（车型未定） | 1970s | [照片](https://commons.wikimedia.org/w/index.php?search=1970s+fire+department+station+wagon&title=Special:MediaSearch&type=image) |
| 109 | 1943 Dodge WC-54 Army Ambulance | Ambulance | 美军救护车 | Dodge WC-54 3/4-ton ambulance | 1943 | [照片](https://commons.wikimedia.org/w/index.php?search=Dodge+WC-54+ambulance&title=Special:MediaSearch&type=image) |
| 110 | 1941 High-Top Harbor Ambulance | Ambulance | 私营高顶救护车 | 1941 high-top ambulance coach on a long passenger-car chassis (Cadillac/Packard/Buick coachwork type)（部分确定） | 1941 | [照片](https://commons.wikimedia.org/w/index.php?search=1941+Cadillac+ambulance&title=Special:MediaSearch&type=image) |
| 111 | Lada 1300 Ambulance (USSR) | Ambulance | 苏联急救 03 | VAZ-2102 (Lada 1300 / Zhiguli) station wagon ambulance (USSR, "Skoraya pomoshch 03" paint) | — | [照片](https://commons.wikimedia.org/w/index.php?search=VAZ-2102+ambulance&title=Special:MediaSearch&type=image) |
| 112 | 1973 LAFD Patient Transport Wagon | Ambulance | 消防局患者转运车 | 1973 US full-size station wagon patient transport（车型未定） | 1973 | [照片](https://commons.wikimedia.org/w/index.php?search=1973+station+wagon+ambulance&title=Special:MediaSearch&type=image) |
| 115 | Volkswagen T1 Red Cross Ambulance | Ambulance | 西德红十字救护车 | Volkswagen Type 2 (T1) Krankenwagen (Type 27) | — | [照片](https://commons.wikimedia.org/w/index.php?search=Volkswagen+T1+Krankenwagen&title=Special:MediaSearch&type=image) |
| 116 | Volkswagen T1 Patient Transport | Ambulance | 西德患者转运 | Volkswagen Type 2 (T1) Krankentransport | — | [照片](https://commons.wikimedia.org/w/index.php?search=Volkswagen+T1+Krankenwagen&title=Special:MediaSearch&type=image) |
| 117 | 1953 Fire Tanker with Water Cannon | Fire Department | 消防水罐车（水炮） | 1950s water tanker with roof monitor（车型未定） | 1953 | [照片](https://commons.wikimedia.org/w/index.php?search=1950s+fire+tanker+truck&title=Special:MediaSearch&type=image) |
| 118 | 1953 Light Rescue Truck | Fire Department | 轻型救援车（有液压剪） | 1950s light rescue truck（车型未定） | 1953 | [照片](https://commons.wikimedia.org/w/index.php?search=1950s+fire+rescue+truck&title=Special:MediaSearch&type=image) |
| 120 | 1958 LA City Open-Cab Fire Engine | Fire Department | 城市消防泵车，敞篷驾驶室 | LA City open-cab pumper, 1958 (likely Crown Firecoach)（部分确定） | 1958 | [照片](https://commons.wikimedia.org/w/index.php?search=Crown+Firecoach+1958&title=Special:MediaSearch&type=image) |
| 121 | 1965 LA City Closed-Cab Fire Engine | Fire Department | 城市消防泵车，封闭驾驶室 | LA City closed-cab pumper, mid-1960s (likely Crown Firecoach)（部分确定） | 1965 | [照片](https://commons.wikimedia.org/w/index.php?search=Crown+Firecoach+1965&title=Special:MediaSearch&type=image) |
| 122 | 1962 LA County Open-Cab Fire Engine | Fire Department | 县消防泵车 | LA County open-cab triple-combination pumper (likely Crown Firecoach type)（部分确定） | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=Crown+Firecoach+county&title=Special:MediaSearch&type=image) |
| 123 | 1952 LAFD Reserve Fire Engine | Fire Department | 后备长头泵车 | long-hood conventional pumper, early 1950s（车型未定） | 1952 | [照片](https://commons.wikimedia.org/w/index.php?search=1952+fire+engine+pumper&title=Special:MediaSearch&type=image) |
| 124 | 1960 LAFD Rescue Squad Truck | Fire Department | 救援队 | 1960 rescue squad utility truck（车型未定） | 1960 | [照片](https://commons.wikimedia.org/w/index.php?search=1960+fire+rescue+squad+truck&title=Special:MediaSearch&type=image) |
| 125 | 1963 LAFD Light and Air Unit | Fire Department | 照明与空气补给车 | 1963 light and air unit (floodlight mast, air cylinders)（车型未定） | 1963 | [照片](https://commons.wikimedia.org/w/index.php?search=fire+department+light+and+air+unit&title=Special:MediaSearch&type=image) |
| 126 | 1967 LAFD Heavy Rescue Truck | Fire Department | 重型救援/清障 | heavy rescue / wrecker body truck, 1967（车型未定） | 1967 | [照片](https://commons.wikimedia.org/w/index.php?search=1967+heavy+rescue+fire+truck&title=Special:MediaSearch&type=image) |
| 127 | 1960 LAFD Quad Fire Truck | Fire Department | Quad 多功能消防车 | 1960 quad (pump, tank, hose, ground ladders)（部分确定） | 1960 | [照片](https://commons.wikimedia.org/w/index.php?search=1960+quad+fire+truck&title=Special:MediaSearch&type=image) |
| 128 | 1962 Brush Patrol 4x4 | Fire Department | 山火巡逻 4x4 | 4x4 pickup with a small tank and pump (brush patrol)（车型未定） | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=1962+brush+fire+truck+4x4&title=Special:MediaSearch&type=image) |
| 129 | 1964 LAFD Rescue Pumper | Fire Department | 救援泵车 | 1964 rescue pumper（部分确定） | 1964 | [照片](https://commons.wikimedia.org/w/index.php?search=1964+rescue+pumper+fire+engine&title=Special:MediaSearch&type=image) |
| 130 | 1958 City Police Patrol Car | Police | CCPD 黑白巡逻车 | US full-size 4-door sedan, black-and-white city police car（车型未定） | 1958 | [照片](https://commons.wikimedia.org/w/index.php?search=1958+police+car&title=Special:MediaSearch&type=image) |
| 131 | 1956 State Highway Patrol Car | Police | 公路巡警车 | US full-size 2-door or 4-door sedan, state highway patrol（车型未定） | 1956 | [照片](https://commons.wikimedia.org/w/index.php?search=1956+highway+patrol+car&title=Special:MediaSearch&type=image) |
| 132 | 1962 Sheriff's Patrol Car | Police | Courtland 警长巡逻车 | 1962 US full-size 4-door sedan, county sheriff（车型未定） | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=1962+sheriff+patrol+car&title=Special:MediaSearch&type=image) |
| 133 | 1964 Unmarked Detective Car | Police | 便衣警探车 | 1964 US full-size sedan, unmarked（车型未定） | 1964 | [照片](https://commons.wikimedia.org/w/index.php?search=1964+unmarked+police+car&title=Special:MediaSearch&type=image) |
| 134 | 1966 City Police Cruiser | Police | CCPD 双灯横杆巡逻车 | 1966 US full-size 4-door sedan with twin-beacon cross bar（车型未定） | 1966 | [照片](https://commons.wikimedia.org/w/index.php?search=1966+police+car&title=Special:MediaSearch&type=image) |
| 135 | 1959 Sheriff's High-Roof Ambulance Wagon | Ambulance | Juniper 县警长救护旅行车 | 1959 US full-size station wagon with high-roof ambulance conversion（车型未定） | 1959 | [照片](https://commons.wikimedia.org/w/index.php?search=1959+station+wagon+ambulance&title=Special:MediaSearch&type=image) |
| 136 | 1964 Sheriff's Carryall Ambulance | Ambulance | Juniper 县警长救护车 | Chevrolet Suburban Carryall (1960-1966 generation) ambulance conversion | 1964 | [照片](https://commons.wikimedia.org/w/index.php?search=Chevrolet+Suburban+Carryall+1964&title=Special:MediaSearch&type=image) |
| 137 | 1962 Sheriff's Patrol and Ambulance Wagon | Ambulance | 警长巡逻兼救护 | 1962 US full-size station wagon, sheriff patrol and ambulance（车型未定） | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=1962+station+wagon+police&title=Special:MediaSearch&type=image) |
| 138 | Volkswagen T1 Fire Brigade Van | Fire Department | 西德消防队 | Volkswagen Type 2 (T1) van, fire brigade | — | [照片](https://commons.wikimedia.org/w/index.php?search=Volkswagen+T1+Feuerwehr&title=Special:MediaSearch&type=image) |
| 139 | Lada 1300 Rural Ambulance | Ambulance | 苏联乡村急救 | VAZ-2102 rural ambulance with roof light box | — | [照片](https://commons.wikimedia.org/w/index.php?search=VAZ-2102+ambulance&title=Special:MediaSearch&type=image) |
| 140 | 1956 Police Paddy Wagon (Variant A) | Police | 押送车（A 款） | 1956 police patrol wagon (paddy wagon)（车型未定） | 1956 | [照片](https://commons.wikimedia.org/w/index.php?search=1956+police+paddy+wagon&title=Special:MediaSearch&type=image) |
| 141 | 1964 Sheriff's Prisoner Van (Variant A) | Police | 警长囚车（A 款） | 1964 compact prisoner van（车型未定） | 1964 | [照片](https://commons.wikimedia.org/w/index.php?search=1964+prisoner+van&title=Special:MediaSearch&type=image) |
| 142 | 1962 Police Personnel Bus (Variant A) | Police | 警察人员巴士（A 款） | 1962 police personnel bus（车型未定） | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=1962+police+bus&title=Special:MediaSearch&type=image) |
| 143 | 1967 Riot Squad Truck (Variant A) | Police | 防暴卡车（闪光弹）（A 款） | 1967 stake-bed riot truck with canvas cover（车型未定） | 1967 | [照片](https://commons.wikimedia.org/w/index.php?search=1967+stake+truck+canvas&title=Special:MediaSearch&type=image) |
| 144 | 1963 Armored Police Truck (Variant A) | Police | 装甲警车（闪光弹）（A 款） | 1963 armored police truck（车型未定） | 1963 | [照片](https://commons.wikimedia.org/w/index.php?search=police+armored+truck+1960s&title=Special:MediaSearch&type=image) |
| 145 | 1965 Police Emergency Service Truck (Variant A) | Police | 紧急勤务卡车（闪光弹）（A 款） | 1965 police emergency service utility truck（车型未定） | 1965 | [照片](https://commons.wikimedia.org/w/index.php?search=police+emergency+service+truck&title=Special:MediaSearch&type=image) |
| 146 | 1962 Police Mobile Command Post (Variant A) | Police | 机动指挥所（A 款） | 1962 bus-bodied mobile command post（车型未定） | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=police+mobile+command+post+bus&title=Special:MediaSearch&type=image) |
| 147 | 1956 Police Paddy Wagon (Variant B) | Police | 押送车（B 款） | 1956 police patrol wagon (paddy wagon) (variant B, separate build)（车型未定） | 1956 | [照片](https://commons.wikimedia.org/w/index.php?search=1956+police+paddy+wagon&title=Special:MediaSearch&type=image) |
| 148 | 1964 Sheriff's Prisoner Van (Variant B) | Police | 警长囚车（B 款） | 1964 compact prisoner van (variant B, separate build)（车型未定） | 1964 | [照片](https://commons.wikimedia.org/w/index.php?search=1964+prisoner+van&title=Special:MediaSearch&type=image) |
| 149 | 1962 Police Personnel Bus (Variant B) | Police | 警察人员巴士（B 款） | 1962 police personnel bus (variant B, separate build)（车型未定） | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=1962+police+bus&title=Special:MediaSearch&type=image) |
| 150 | 1967 Riot Squad Truck (Variant B) | Police | 防暴卡车（闪光弹）（B 款） | 1967 stake-bed riot truck with canvas cover (variant B, separate build)（车型未定） | 1967 | [照片](https://commons.wikimedia.org/w/index.php?search=1967+stake+truck+canvas&title=Special:MediaSearch&type=image) |
| 151 | 1963 Armored Police Truck (Variant B) | Police | 装甲警车（闪光弹）（B 款） | 1963 armored police truck (variant B, separate build)（车型未定） | 1963 | [照片](https://commons.wikimedia.org/w/index.php?search=police+armored+truck+1960s&title=Special:MediaSearch&type=image) |
| 152 | 1965 Police Emergency Service Truck (Variant B) | Police | 紧急勤务卡车（闪光弹）（B 款） | 1965 police emergency service utility truck (variant B, separate build)（车型未定） | 1965 | [照片](https://commons.wikimedia.org/w/index.php?search=police+emergency+service+truck&title=Special:MediaSearch&type=image) |
| 153 | 1962 Police Mobile Command Post (Variant B) | Police | 机动指挥所（B 款） | 1962 bus-bodied mobile command post (variant B, separate build)（车型未定） | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=police+mobile+command+post+bus&title=Special:MediaSearch&type=image) |
| 154 | 1956 Ford Sunliner Police Convertible | Police | CCPD 敞篷巡逻车 | 1956 Ford Fairlane Sunliner convertible | 1956 | [照片](https://commons.wikimedia.org/w/index.php?search=1956+Ford+Sunliner&title=Special:MediaSearch&type=image) |
| 155 | 1962 Chevrolet Impala Sheriff's Convertible | Police | 警长敞篷巡逻车 | 1962 Chevrolet Impala convertible | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=1962+Chevrolet+Impala+convertible&title=Special:MediaSearch&type=image) |
| 156 | Shanghai Traffic Patrol Convertible (1970s) | Police | 上海交通巡逻敞篷车 | Shanghai traffic patrol convertible, 1970s | 1970s | [照片](https://commons.wikimedia.org/w/index.php?search=Shanghai+SH760+convertible&title=Special:MediaSearch&type=image) |
| 157 | 1952 Ford Customline Federal Agents' Sedan | Police | 联邦探员便衣车 | 1952 Ford Customline 4-door sedan | 1952 | [照片](https://commons.wikimedia.org/w/index.php?search=1952+Ford+Customline&title=Special:MediaSearch&type=image) |
| 158 | 1959 Chevrolet Biscayne Federal Agents' Sedan | Police | 联邦探员便衣车 | 1959 Chevrolet Biscayne 4-door sedan | 1959 | [照片](https://commons.wikimedia.org/w/index.php?search=1959+Chevrolet+Biscayne&title=Special:MediaSearch&type=image) |
| 159 | 1964 Ford Custom 500 Federal Agents' Sedan | Police | 联邦探员便衣车 | 1964 Ford Custom 500 4-door sedan | 1964 | [照片](https://commons.wikimedia.org/w/index.php?search=1964+Ford+Custom+500&title=Special:MediaSearch&type=image) |
| 160 | 1975 Dodge B-200 LAFD Rescue Ambulance | Ambulance | 消防局 RA 救护车 | 1975 Dodge B-200 Tradesman van rescue ambulance | 1975 | [照片](https://commons.wikimedia.org/w/index.php?search=1975+Dodge+Tradesman+ambulance&title=Special:MediaSearch&type=image) |
| 161 | 1969 Chevrolet Suburban LAFD Rescue Ambulance | Ambulance | 消防局 RA 救护车 | 1969 Chevrolet Suburban raised-roof rescue ambulance | 1969 | [照片](https://commons.wikimedia.org/w/index.php?search=1969+Chevrolet+Suburban+ambulance&title=Special:MediaSearch&type=image) |
| 162 | 1944 Dodge WC-54 Army Ambulance (Winter) | Ambulance | 美军救护车（冬季涂装） | Dodge WC-54 3/4-ton ambulance, winter paint | 1944 | [照片](https://commons.wikimedia.org/w/index.php?search=Dodge+WC-54+ambulance&title=Special:MediaSearch&type=image) |
| 163 | 1960 CCPD Armored Prisoner Transport | Police | CCPD 装甲押送车（虚构） | fictional 1960 4x4 armored prisoner truck（虚构） | 1960 | [照片](https://commons.wikimedia.org/w/index.php?search=armored+prisoner+transport&title=Special:MediaSearch&type=image) |
| 164 | 1960 Sheriff's Armored Prisoner Transport | Police | 警长装甲押送车（虚构） | fictional 1960 4x4 armored prisoner truck（虚构） | 1960 | [照片](https://commons.wikimedia.org/w/index.php?search=armored+prisoner+transport&title=Special:MediaSearch&type=image) |
| 165 | 1946 Chevrolet Sedan Delivery Ambulance | Ambulance | 救护车 | 1946 Chevrolet Stylemaster sedan delivery ambulance | 1946 | [照片](https://commons.wikimedia.org/w/index.php?search=1946+Chevrolet+sedan+delivery&title=Special:MediaSearch&type=image) |
| 166 | 1946 Chevrolet Fire Chief's Car | Fire Department | CCFD 消防指挥车（指挥所按钮） | 1946 Chevrolet Stylemaster sedan delivery, fire chief car | 1946 | [照片](https://commons.wikimedia.org/w/index.php?search=1946+Chevrolet+sedan+delivery&title=Special:MediaSearch&type=image) |
| 167 | 1958 General Creek 18 m Turntable Ladder | Fire Department | General Creek 18 米云梯 | 18 m light turntable ladder on a 1950s truck chassis (European DL 18 class)（部分确定） | 1958 | [照片](https://commons.wikimedia.org/w/index.php?search=DL+18+turntable+ladder&title=Special:MediaSearch&type=image) |
| 168 | 1960s Maple Leaf 18 m Turntable Ladder | Fire Department | Maple Leaf 18 米云梯 | 18 m light turntable ladder (same model as GC)（部分确定） | 1960s | [照片](https://commons.wikimedia.org/w/index.php?search=DL+18+turntable+ladder&title=Special:MediaSearch&type=image) |
| 169 | 1963 CCFD Fire Convertible | Fire Department | CCFD 快速敞篷消防车（虚构用途） | Porsche 356 cabriolet lines (no badges), fictional fire use | 1963 | [照片](https://commons.wikimedia.org/w/index.php?search=Porsche+356+cabriolet&title=Special:MediaSearch&type=image) |
| 170 | 1963 General Creek Fire Convertible | Fire Department | General Creek 敞篷消防车（虚构用途） | Porsche 356 cabriolet lines (no badges), fictional fire use | 1963 | [照片](https://commons.wikimedia.org/w/index.php?search=Porsche+356+cabriolet&title=Special:MediaSearch&type=image) |
| 171 | 1962 Open First-Aid Car | Ambulance | 廉价敞篷急救车（不拉患者） | Citroen 2CV (open roof), fictional first-aid use | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=Citroen+2CV&title=Special:MediaSearch&type=image) |
| 172 | 1971 Doorless First-Aid Roadster | Ambulance | 无门急救敞篷车（不拉患者） | Mini Moke, fictional first-aid use | 1971 | [照片](https://commons.wikimedia.org/w/index.php?search=Mini+Moke&title=Special:MediaSearch&type=image) |
| 173 | 1974 Type I Box ALS Ambulance | Ambulance | ALS 救护车 Type I | Type I modular box ambulance on a 1-ton pickup chassis (e.g. Ford F-350 / Chevrolet C30 with a coachbuilder box)（部分确定） | 1974 | [照片](https://commons.wikimedia.org/w/index.php?search=1974+Type+I+ambulance&title=Special:MediaSearch&type=image) |
| 174 | 1974 Type II Van ALS Ambulance | Ambulance | ALS 救护车 Type II | Type II van ambulance on a full-size van (Ford Econoline E-300 / Dodge B300 / Chevrolet G30)（部分确定） | 1974 | [照片](https://commons.wikimedia.org/w/index.php?search=1974+Type+II+van+ambulance&title=Special:MediaSearch&type=image) |
| 175 | 1972 Coachbuilt Wagon ALS Ambulance | Ambulance | 「ALS」加长旅行车救护（见文末讨论） | stretched coachbuilt station-wagon ambulance (Cadillac-based, e.g. Miller-Meteor or Superior style)（部分确定） | 1972 | [照片](https://commons.wikimedia.org/w/index.php?search=Miller-Meteor+Cadillac+ambulance+1972&title=Special:MediaSearch&type=image) |
| 176 | 1976 Mercedes-Benz L 409 Doctor Ambulance | Ambulance | 西德急诊医生救护车 NAW | Mercedes-Benz T2 "Duesseldorfer" high-roof Notarztwagen | 1976 | [照片](https://commons.wikimedia.org/w/index.php?search=Mercedes-Benz+T2+Notarztwagen&title=Special:MediaSearch&type=image) |
| 177 | 1976 Volkswagen LT 31 Doctor Ambulance | Ambulance | 西德 NAW | Volkswagen LT 31 high-roof ambulance (Binz) | 1976 | [照片](https://commons.wikimedia.org/w/index.php?search=Volkswagen+LT+ambulance+Binz&title=Special:MediaSearch&type=image) |
| 178 | 1969 Hanomag-Henschel F 46 Doctor Ambulance | Ambulance | 西德 NAW | Hanomag-Henschel F-series high-roof ambulance (Binz) | 1969 | [照片](https://commons.wikimedia.org/w/index.php?search=Hanomag-Henschel+F+Krankenwagen&title=Special:MediaSearch&type=image) |
| 179 | 1968 CCFD Dive Rescue Truck | Fire Department | CCFD 潜水救援 | 1-ton utility body truck (Chevrolet/GMC/Ford)（车型未定） | 1968 | [照片](https://commons.wikimedia.org/w/index.php?search=1968+utility+body+truck+fire+department&title=Special:MediaSearch&type=image) |
| 180 | 1970 CCFD Dive and Water Support Step Van | Fire Department | CCFD 潜水与水上支援 | forward-control step van (Chevrolet P-series / Grumman Olson type)（部分确定） | 1970 | [照片](https://commons.wikimedia.org/w/index.php?search=step+van+fire+department&title=Special:MediaSearch&type=image) |
| 181 | 1969 CCPD Highway Patrol Pursuit Coupe | Police | CCPD 公路追缉车 | 1969 US mid-size 2-door coupe (pursuit)（车型未定） | 1969 | [照片](https://commons.wikimedia.org/w/index.php?search=1969+police+pursuit+car&title=Special:MediaSearch&type=image) |
| 182 | 1971 CCPD Slicktop Pursuit Coupe | Police | CCPD 无灯追缉车 | 1971 US mid-size 2-door coupe, slicktop（车型未定） | 1971 | [照片](https://commons.wikimedia.org/w/index.php?search=1971+police+pursuit+car&title=Special:MediaSearch&type=image) |
| 183 | 1973 Dodge W300 Four-Wheel-Drive Rescue Ambulance | Ambulance | 全地形救护（帆布篷） | 1973 Dodge W300 Power Wagon 4x4 pickup, open-bed rescue ambulance | 1973 | [照片](https://commons.wikimedia.org/w/index.php?search=Dodge+W300+Power+Wagon&title=Special:MediaSearch&type=image) |
| 184 | 1958 Bell 47G-2 Police Patrol Helicopter | Police | CCPD 巡逻直升机 | Bell 47G-2 (1955-) | 1958 | [照片](https://commons.wikimedia.org/w/index.php?search=Bell+47G+police+helicopter&title=Special:MediaSearch&type=image) |
| 185 | 1962 Hiller UH-12E Police Patrol Helicopter | Police | CCPD 巡逻直升机 | Hiller UH-12E (1959-) | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=Hiller+UH-12E&title=Special:MediaSearch&type=image) |
| 186 | 1956 Sikorsky S-55 Police Utility Helicopter | Police | 警用运输直升机 | Sikorsky S-55 (1949-1959) | 1956 | [照片](https://commons.wikimedia.org/w/index.php?search=Sikorsky+S-55&title=Special:MediaSearch&type=image) |
| 187 | 1966 Bell 204B Sheriff's Utility Helicopter | Police | 警长直升机 | Bell 204B (1963-) | 1966 | [照片](https://commons.wikimedia.org/w/index.php?search=Bell+204B&title=Special:MediaSearch&type=image) |
| 188 | Willys M170 Army Litter Jeep | Ambulance | 美军担架吉普（雨篷） | Willys M170 1/4-ton long-wheelbase ambulance jeep (1953-1963) | — | [照片](https://commons.wikimedia.org/w/index.php?search=Willys+M170+ambulance+jeep&title=Special:MediaSearch&type=image) |
| 189 | Willys M170 Mountain Rescue Litter Jeep | Ambulance | 山区消防救援担架吉普（雨篷） | Willys M170, surplus, rural fire department rescue | — | [照片](https://commons.wikimedia.org/w/index.php?search=Willys+M170+jeep&title=Special:MediaSearch&type=image) |

## 人员（37 种）

| 编号 | 游戏里的名字 | 部门 | 设定 | 年代 | 真实照片 |
| --- | --- | --- | --- | --- | --- |
| 027 | Private Ambulance EMT | Ambulance | 私营救护 EMT（模组自带图） | — | [照片](https://commons.wikimedia.org/w/index.php?search=1970s+emergency+medical+technician&title=Special:MediaSearch&type=image) |
| 028 | Army Litter Team | Ambulance | 陆军担架队（能稳定） | — | [照片](https://commons.wikimedia.org/w/index.php?search=army+litter+bearers+1950s&title=Special:MediaSearch&type=image) |
| 029 | Ambulance Attendant Stretcher Team | Ambulance | 担架员担架队（能稳定） | — | [照片](https://commons.wikimedia.org/w/index.php?search=ambulance+attendants+1960s&title=Special:MediaSearch&type=image) |
| 030 | Senior Ambulance Attendant | Ambulance | 资深担架员（皮包，稳定 ≥50%） | — | [照片](https://commons.wikimedia.org/w/index.php?search=ambulance+attendant+1960s&title=Special:MediaSearch&type=image) |
| 031 | Army Aid Man | Ambulance | 陆军救护兵 | — | [照片](https://commons.wikimedia.org/w/index.php?search=US+Army+medic+1950s&title=Special:MediaSearch&type=image) |
| 040 | City Patrolman (1960) | Police | CCPD 巡警 | 1960 | [照片](https://commons.wikimedia.org/w/index.php?search=1960+police+officer+uniform&title=Special:MediaSearch&type=image) |
| 041 | State Highway Patrolman (1962) | Police | Courtland 公路巡警 | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=1962+highway+patrol+officer&title=Special:MediaSearch&type=image) |
| 042 | Highway Patrol Motor Officer (1962) | Police | 公路巡警摩托警 | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+motorcycle+police+officer&title=Special:MediaSearch&type=image) |
| 043 | Sheriff's Deputy (1960) | Police | Courtland 警长副手 | 1960 | [照片](https://commons.wikimedia.org/w/index.php?search=1960+sheriff+deputy&title=Special:MediaSearch&type=image) |
| 044 | Uniformed City Policewoman (1960) | Police | CCPD 制服女警 | 1960 | [照片](https://commons.wikimedia.org/w/index.php?search=1960+policewoman+uniform&title=Special:MediaSearch&type=image) |
| 045 | Juvenile Division Policewoman (1960) | Police | 少年科女警 | 1960 | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+policewoman&title=Special:MediaSearch&type=image) |
| 046 | City Police Sergeant (1960) | Police | CCPD 警长（巡佐） | 1960 | [照片](https://commons.wikimedia.org/w/index.php?search=1960+police+sergeant&title=Special:MediaSearch&type=image) |
| 047 | State Highway Patrol Sergeant (1962) | Police | 公路巡警巡佐 | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+highway+patrol+sergeant&title=Special:MediaSearch&type=image) |
| 048 | Sheriff's Sergeant (1960) | Police | 警长巡佐 | 1960 | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+sheriff+sergeant&title=Special:MediaSearch&type=image) |
| 049 | Riot Line Officer (1965) | Police | 防暴警（闪光弹/盾） | 1965 | [照片](https://commons.wikimedia.org/w/index.php?search=1965+riot+police+helmet+baton&title=Special:MediaSearch&type=image) |
| 050 | Riot Officer with Gas Mask (1965) | Police | 防暴警，防毒面具 | 1965 | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+riot+police+gas+mask&title=Special:MediaSearch&type=image) |
| 051 | Riot Officer in Flak Vest (1966) | Police | 防暴警，防弹背心 | 1966 | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+police+flak+vest&title=Special:MediaSearch&type=image) |
| 052 | Riot Squad Sergeant (1965) | Police | 防暴队巡佐（可谈判） | 1965 | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+riot+squad&title=Special:MediaSearch&type=image) |
| 053 | Plainclothes Detective (1962) | Police | 便衣警探（可谈判） | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+police+detective+suit&title=Special:MediaSearch&type=image) |
| 054 | Detective in Trench Coat (1962) | Police | 风衣警探 | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+detective+trench+coat&title=Special:MediaSearch&type=image) |
| 055 | Detective Lieutenant (1962) | Police | 警探警督 | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+detective+lieutenant&title=Special:MediaSearch&type=image) |
| 056 | Policewoman Detective (1962) | Police | 女警探 | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+policewoman+detective&title=Special:MediaSearch&type=image) |
| 057 | Private Investigator (1962) | Police | 私家侦探（侦查房屋） | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+private+investigator&title=Special:MediaSearch&type=image) |
| 058 | Private Investigator in Flak Vest (1964) | Police | 私家侦探，背心 | 1964 | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+private+detective&title=Special:MediaSearch&type=image) |
| 059 | Private Investigator on Night Duty (1962) | Police | 夜班私家侦探 | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+private+investigator+night&title=Special:MediaSearch&type=image) |
| 060 | Firefighter in Turnout Coat (1962) | Fire Department | 老消防员（可组消防担架队） | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+firefighter+turnout+coat+leather+helmet&title=Special:MediaSearch&type=image) |
| 061 | Firefighter with Air Pack (1962) | Fire Department | 背空气瓶消防员 | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+firefighter+Scott+Air-Pak&title=Special:MediaSearch&type=image) |
| 062 | Fire Apparatus Engineer (1962) | Fire Department | 消防车驾驶员/泵操作 | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=fire+apparatus+engineer+1960s&title=Special:MediaSearch&type=image) |
| 063 | Fire Captain (1962) | Fire Department | 消防队长（白盔） | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+fire+captain+white+helmet&title=Special:MediaSearch&type=image) |
| 064 | Private Ambulance Attendant (1962) | Ambulance | 私营担架员 | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+ambulance+attendant+white+uniform&title=Special:MediaSearch&type=image) |
| 065 | Ambulance Driver and Attendant (1962) | Ambulance | 救护车司机兼担架员（只能稳定 ≥3/4） | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+ambulance+driver&title=Special:MediaSearch&type=image) |
| 066 | Night-Shift Ambulance Attendant (1962) | Ambulance | 夜班担架员 | 1962 | [照片](https://commons.wikimedia.org/w/index.php?search=ambulance+attendant+1960s&title=Special:MediaSearch&type=image) |
| 067 | Ambulance Medical Student Intern | Ambulance | 医学生实习急救员 | — | [照片](https://commons.wikimedia.org/w/index.php?search=ambulance+intern+1960s&title=Special:MediaSearch&type=image) |
| 068 | County Hospital Ambulance Attendant | Ambulance | 县医院急救员 | — | [照片](https://commons.wikimedia.org/w/index.php?search=1970s+county+paramedic&title=Special:MediaSearch&type=image) |
| 069 | Emergency Physician (1960s) | Ambulance | 急诊医生（男） | 1960s | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+doctor+white+coat&title=Special:MediaSearch&type=image) |
| 070 | Emergency Physician, Female (1960s) | Ambulance | 急诊医生（女） | 1960s | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+female+doctor&title=Special:MediaSearch&type=image) |
| 071 | Fire Rescueman (1966) | Fire Department | 消防急救员（ACLS 稳定，不加血） | 1966 | [照片](https://commons.wikimedia.org/w/index.php?search=1960s+fire+rescue+squad+firefighter&title=Special:MediaSearch&type=image) |

---

# Claude 对「1972 Coach ALS Ambulance」（175 号）的看法

**结论：按 1972 年的标准，它只能叫「可以执行 ALS 任务的老式车」，车本身不是 ALS 车；建议保留，但改名、改定位。**

| 角度 | 事实 | 对 175 号的意义 |
| --- | --- | --- |
| ALS 的起点 | 1969–1970 年迈阿密、西雅图、洛杉矶县才开始训练第一批 paramedic；1970 年加州 Wedworth-Townsend 法案第一次给 paramedic 合法地位 | 1972 年 ALS 刚起步，全美绝大多数救护车还是 BLS 或只有「担架员」 |
| ALS 看的是人 | ALS = 车上有 paramedic + 除颤器 / 心电遥测 / 药物，不是某种车身 | 车上坐的是 paramedic 就算在执行 ALS，坐担架员就不算 |
| 这种车身 | 凯迪拉克底盘的旅行车/组合车（Miller-Meteor、Superior）是当时最常见的救护车，70 年代初开始被面包车取代，1979 年前后在美国基本淘汰 | 1972 年用它跑 paramedic 很真实，属于「过渡期」 |
| 车内空间 | 车厢净高只有 48–54 英寸，人在后面只能跪着 / 弯腰操作 | 1974 年联邦标准 KKK-A-1822 出来后，Type I / II / III 才是标准 ALS 车 |
| 真实例子 | 有救援队 1972 年买 Miller-Meteor 凯迪拉克救护车，很快就让位给更宽敞的福特面包车 | 「先有 paramedic，后有合适的车」是当年的真实顺序 |

**保留它的依据**
1. 它代表 1970–1974 年这个真实的过渡期：paramedic 已经有了，KKK 标准车还没普及，很多地方只能用凯迪拉克旅行车救护。
2. 模组里它是唯一一辆「开始有 ALS 的 1972 年」车，正好接在 1960 年代担架员车和 1974 年 Type I / II 之间，时间线不断。
3. 外观和 173 / 174 号的箱式、面包车式完全不同，玩家一眼能分清。

**建议改法**（等你决定）
- 改名：「1972 Coachbuilt Paramedic Ambulance (early ALS)」，说明里写明「早期 paramedic 用改装的旅行车救护车」。
- 默认车组用县医院急救员（68 号）或 paramedic，不用担架员。
- 游戏平衡：比 173 / 174 快（轿车底盘），但车内窄：只拉 1 个患者，后面只能坐 1 个急救员。

来源：
[LA County EMS 历史时间线](https://dhs.lacounty.gov/emergency-medical-services-agency/home/who-we-are/historical-timeline) ·
[Paramedics in the United States（维基百科）](https://en.wikipedia.org/wiki/Paramedics_in_the_United_States) ·
[EMS World：现代美国 EMS 时间线](https://www.hmpgloballearningnetwork.com/site/emsworld/article/219388/timeline-modern-american-ems) ·
[Combination car（维基百科）](https://en.wikipedia.org/wiki/Combination_car_(hearse)) ·
[KKK-A-1822A（明尼苏达州 EMS 存档）](https://mn.gov/oems/assets/KKK-A-1822A_tcm1221-740512.pdf) ·
[Jalopnik：1972 Cadillac Ambulance](https://jalopnik.com/1972-cadillac-ambulance-the-jalopnik-classic-review-451542214) ·
[IMCDb：1974-76 Miller-Meteor Lifeliner 54″](https://imcdb.org/vehicle_1570068-Cadillac-Ambulance-1974.html)
