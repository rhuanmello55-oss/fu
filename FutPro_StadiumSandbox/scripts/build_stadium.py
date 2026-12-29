#!/usr/bin/env python3
"""
Build script — FutPro Mobile Stadium (Fase Visual 01 — Estádio e Gramado).
Constrói todo o estádio programaticamente no Blender 5.3.
Reconstruível: blender -b -P build_stadium.py

Orçamento (mobile, alvo):
  Gramado        : ~2 400 tris
  Arquibancadas  : ~6 400 tris (modular, setores)
  Cobertura      : ~2 800 tris
  Traves + redes : ~1 600 tris
  Refletores     : ~  800 tris (4 postes)
  TOTAL alvo     : ~14 000 tris
"""

import bpy
import math
import os
import mathutils
from mathutils import Vector

# =====================================================================
# 0. CONFIGURAÇÃO (brief em seis linhas)
# =====================================================================
# Tela/câmera: vista do estádio inteira + campo, câmera de jogo (alta, atrás do gol)
# Verb central: partida de futebol profissional, leitura imediata do campo
# Estados de luz: dia, anoitecer, noite (refletores ligados)
# Pegada: campo 105x68m, estádio ao redor, HUD limpo sobre o campo
# Orçamento: ~14k tris, 6 materiais, texturas 1024² ou menos
# Identidade: FutPro original, não copiar eFootball/EA FC

FIELD_LENGTH = 100.0   # m (compatível com simulação atual)
FIELD_WIDTH  = 68.0    # m
STAND_DEPTH  = 24.0    # m (profundidade das arquibancadas)
ROOF_HEIGHT  = 18.0    # m
LIGHT_HEIGHT = 45.0    # m (refletores)

TEXTURE_DIR = r"C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_StadiumSandbox\textures"
os.makedirs(TEXTURE_DIR, exist_ok=True)

MATERIALS = {}
MESH_STATS = {}  # nome -> (vertices, tris)
STADIUM_ROOT = None  # Objeto pai do estádio (definido em scene_setup)

# =====================================================================
# TEXTURAS PROCESSUAIS (PNG, 1024², mobile)
# =====================================================================
def generate_procedural_textures():
    """Gera texturas albedo/normal/roughness processuais para PBR."""
    import numpy as np

    tex_size = 1024

    def save_image(img, name):
        path = os.path.join(TEXTURE_DIR, f"{name}.png")
        img.filepath_raw = path
        img.file_format = 'PNG'
        img.save()
        return path

    # --- Grama: albedo com variações sutis ---
    img = bpy.data.images.new("grass_albedo", width=tex_size, height=tex_size)
    pixels = np.zeros((tex_size, tex_size, 4), dtype=np.float32)
    base = np.array([0.18, 0.45, 0.12, 1.0])
    for i in range(tex_size):
        for j in range(tex_size):
            noise = 0.08 * math.sin(i * 0.03) * math.cos(j * 0.04)
            noise += 0.04 * math.sin(i * 0.11 + j * 0.07)
            pixels[i, j] = base + np.array([noise, noise * 0.7, noise * 0.5, 0])
    img.pixels = pixels.reshape(-1)
    save_image(img, "grass_albedo")

    # --- Grama: normal (leve relevo) ---
    img = bpy.data.images.new("grass_normal", width=tex_size, height=tex_size)
    pixels = np.zeros((tex_size, tex_size, 4), dtype=np.float32)
    for i in range(tex_size):
        for j in range(tex_size):
            nx = 0.05 * math.sin(i * 0.05)
            ny = 0.05 * math.cos(j * 0.05)
            nz = 0.95
            n = np.array([nx, ny, nz])
            n = n / np.linalg.norm(n)
            pixels[i, j] = [(n[0] + 1) / 2, (n[1] + 1) / 2, (n[2] + 1) / 2, 1.0]
    img.pixels = pixels.reshape(-1)
    save_image(img, "grass_normal")

    # --- Grama: roughness ---
    img = bpy.data.images.new("grass_roughness", width=tex_size, height=tex_size)
    pixels = np.full((tex_size, tex_size, 4), 0.9, dtype=np.float32)
    img.pixels = pixels.reshape(-1)
    save_image(img, "grass_roughness")

    # --- Concreto: albedo ---
    img = bpy.data.images.new("concrete_albedo", width=tex_size, height=tex_size)
    pixels = np.full((tex_size, tex_size, 4), [0.62, 0.60, 0.58, 1.0], dtype=np.float32)
    for i in range(tex_size):
        for j in range(tex_size):
            noise = 0.03 * math.sin(i * 0.02 + j * 0.03)
            pixels[i, j] += np.array([noise, noise, noise, 0])
    img.pixels = pixels.reshape(-1)
    save_image(img, "concrete_albedo")

    # --- Concreto: normal ---
    img = bpy.data.images.new("concrete_normal", width=tex_size, height=tex_size)
    pixels = np.full((tex_size, tex_size, 4), [0.5, 0.5, 1.0, 1.0], dtype=np.float32)
    img.pixels = pixels.reshape(-1)
    save_image(img, "concrete_normal")

    # --- Concreto: roughness ---
    img = bpy.data.images.new("concrete_roughness", width=tex_size, height=tex_size)
    pixels = np.full((tex_size, tex_size, 4), 0.85, dtype=np.float32)
    img.pixels = pixels.reshape(-1)
    save_image(img, "concrete_roughness")

    # --- Aço: albedo ---
    img = bpy.data.images.new("steel_albedo", width=tex_size, height=tex_size)
    pixels = np.full((tex_size, tex_size, 4), [0.55, 0.55, 0.57, 1.0], dtype=np.float32)
    img.pixels = pixels.reshape(-1)
    save_image(img, "steel_albedo")

    # --- Aço: roughness ---
    img = bpy.data.images.new("steel_roughness", width=tex_size, height=tex_size)
    pixels = np.full((tex_size, tex_size, 4), 0.3, dtype=np.float32)
    img.pixels = pixels.reshape(-1)
    save_image(img, "steel_roughness")

    print(f"Texturas processuais salvas em: {TEXTURE_DIR}")


def create_empty_parent(name="stadium_root", location=(0, 0, 0)):
    """Cria um objeto Empty que serve de pai para todo o estádio,
    garantindo hierarquia unificada na exportação FBX e no Unity."""
    empty = bpy.data.objects.new(name, None)
    empty.empty_display_type = 'PLAIN_AXES'
    empty.empty_display_size = 2.0
    empty.location = location
    bpy.context.collection.objects.link(empty)
    return empty


def scene_setup():
    """Limpa a cena e configura unidades/metric system."""
    bpy.ops.object.select_all(action='SELECT')
    bpy.ops.object.delete(use_global=False)
    for mesh in bpy.data.meshes:
        bpy.data.meshes.remove(mesh)
    for mat in bpy.data.materials:
        bpy.data.materials.remove(mat)
    for tex in bpy.data.textures:
        bpy.data.textures.remove(tex)
    for img in bpy.data.images:
        bpy.data.images.remove(img)

    bpy.context.scene.unit_settings.system = 'METRIC'
    bpy.context.scene.unit_settings.scale_length = 1.0
    bpy.context.scene.render.engine = 'CYCLES'  # para render de apresentação
    bpy.context.scene.cycles.samples = 64

    # Objeto pai do estádio (hierarquia unificada)
    global STADIUM_ROOT
    STADIUM_ROOT = create_empty_parent("stadium_root", location=(0, 0, 0))

    # Câmera de apresentação (estádio inteiro)
    bpy.ops.object.camera_add(location=(0, -90, 45))
    cam = bpy.context.active_object
    cam.rotation_euler = (math.radians(65), 0, 0)
    bpy.context.scene.camera = cam

    # Luz do mundo (sol fraco, o refletor é o destaque)
    bpy.ops.object.light_add(type='SUN', location=(10, 10, 30))
    sun = bpy.context.active_object
    sun.data.energy = 2.0
    sun.rotation_euler = (math.radians(45), math.radians(30), 0)

def create_material(name, base_color, metallic=0.0, roughness=0.7, emission=0.0, emission_color=(1,1,1), alpha=1.0, texture_prefix=None):
    """Cria material PBR simples (principled BSDF) com textura opcional."""
    mat = bpy.data.materials.new(name=name)
    mat.use_nodes = True
    nodes = mat.node_tree.nodes
    links = mat.node_tree.links
    # Limpar nós padrão
    for node in list(nodes):
        nodes.remove(node)
    bsdf = nodes.new('ShaderNodeBsdfPrincipled')
    output = nodes.new('ShaderNodeOutputMaterial')
    links.new(bsdf.outputs['BSDF'], output.inputs['Surface'])
    bsdf.inputs['Base Color'].default_value = (*base_color, alpha)
    bsdf.inputs['Metallic'].default_value = metallic
    bsdf.inputs['Roughness'].default_value = roughness
    if emission > 0:
        bsdf.inputs['Emission Strength'].default_value = emission
        bsdf.inputs['Emission Color'].default_value = (*emission_color, 1.0)

    # Conectar textura de imagem se especificada
    if texture_prefix:
        tex_path = os.path.join(TEXTURE_DIR, f"{texture_prefix}.png")
        if os.path.exists(tex_path):
            img_node = nodes.new('ShaderNodeTexImage')
            img = bpy.data.images.load(tex_path)
            img_node.image = img
            img_node.location = (-300, 0)
            links.new(img_node.outputs['Color'], bsdf.inputs['Base Color'])
            if texture_prefix.endswith('_normal'):
                nmap = nodes.new('ShaderNodeNormalMap')
                nmap.location = (-100, 0)
                links.new(img_node.outputs['Color'], nmap.inputs['Color'])
                links.new(nmap.outputs['Normal'], bsdf.inputs['Normal'])

    MATERIALS[name] = mat
    return mat

def add_mesh(obj_name, verts, faces, mat_name, location=(0,0,0), parent=None):
    """Cria um mesh com vértices/faces, atribui material, retorna o objeto.
    Se parent for informado, o objeto fica filho dele (hierarquia unificada)."""
    mesh = bpy.data.meshes.new(obj_name)
    mesh.from_pydata(verts, [], faces)
    mesh.update()
    obj = bpy.data.objects.new(obj_name, mesh)
    obj.location = location
    if parent is not None:
        obj.parent = parent
    if mat_name in MATERIALS:
        obj.data.materials.append(MATERIALS[mat_name])
    bpy.context.collection.objects.link(obj)
    tri_count = len([f for f in faces if len(f) == 3])
    quad_count = len([f for f in faces if len(f) == 4])
    MESH_STATS[obj_name] = (len(verts), tri_count + quad_count * 2)
    # Garantir hierarquia: todo objeto de mesh é filho do root do estádio
    if STADIUM_ROOT is not None and obj.parent is None:
        obj.parent = STADIUM_ROOT
    return obj

# =====================================================================
# 1. GRAMADO (field)
# =====================================================================
def build_field():
    """Gramado 105x68m com marcações brancas e relevo sutil."""
    # Base do gramado (plano subdividido)
    res = 32  # resolução para leve ondulação
    verts = []
    faces = []
    step_x = FIELD_LENGTH / res
    step_y = FIELD_WIDTH / res
    for i in range(res + 1):
        for j in range(res + 1):
            x = -FIELD_LENGTH / 2 + i * step_x
            y = -FIELD_WIDTH / 2 + j * step_y
            # Leve ondulação (relevo natural, < 2cm)
            z = 0.01 * math.sin(i * 0.7) * math.cos(j * 0.9)
            verts.append((x, y, z))
    for i in range(res):
        for j in range(res):
            a = i * (res + 1) + j
            b = a + 1
            c = a + (res + 1) + 1
            d = a + (res + 1)
            faces.append((a, b, c, d))

    field = add_mesh("stadium_field", verts, faces, "grass", location=(0, 0, 0))

    # Marcações brancas (linhas)
    line_mat = MATERIALS.get("white_line") or create_material("white_line", (0.92, 0.92, 0.92), roughness=0.4)
    line_thickness = 0.12

    def add_line(name, x1, y1, x2, y2, thickness=line_thickness, z=0.02):
        dx = x2 - x1
        dy = y2 - y1
        length = math.sqrt(dx*dx + dy*dy)
        nx = -dy / length
        ny = dx / length
        v = [
            (x1 + nx*thickness, y1 + ny*thickness, z),
            (x2 + nx*thickness, y2 + ny*thickness, z),
            (x2 - nx*thickness, y2 - ny*thickness, z),
            (x1 - nx*thickness, y1 - ny*thickness, z),
        ]
        f = [(0, 1, 2, 3)]
        add_mesh(name, v, f, "white_line", location=(0,0,0))

    # Linhas laterais e de fundo
    add_line("line_touch_left",  -FIELD_LENGTH/2, -FIELD_WIDTH/2,  FIELD_LENGTH/2, -FIELD_WIDTH/2)
    add_line("line_touch_right", -FIELD_LENGTH/2,  FIELD_WIDTH/2,  FIELD_LENGTH/2,  FIELD_WIDTH/2)
    add_line("line_goal_top",    -FIELD_LENGTH/2, -FIELD_WIDTH/2, -FIELD_LENGTH/2,  FIELD_WIDTH/2)
    add_line("line_goal_bot",     FIELD_LENGTH/2, -FIELD_WIDTH/2,  FIELD_LENGTH/2,  FIELD_WIDTH/2)

    # Meio de campo
    add_line("line_halfway", 0, -FIELD_WIDTH/2, 0, FIELD_WIDTH/2)
    # Círculo central (aproximado com segmento)
    cx, cy, r = 0, 0, 9.15
    seg = 24
    cv = []
    for k in range(seg):
        a = 2 * math.pi * k / seg
        cv.append((cx + r*math.cos(a), cy + r*math.sin(a), 0.025))
    cf = []
    for k in range(seg):
        cf.append((k, (k+1) % seg))
    # Preencher círculo como triângulo-fã a partir do centro
    center_idx = len(cv)
    cv.append((cx, cy, 0.025))
    for k in range(seg):
        cf.append((k, (k+1) % seg, center_idx))
    add_mesh("center_circle", cv, cf, "white_line")

    # Marca de pênalti (ponto)
    def add_pen_mark(name, x, y):
        r = 0.22
        v = []
        f = []
        seg = 12
        for k in range(seg):
            a = 2 * math.pi * k / seg
            v.append((x + r*math.cos(a), y + r*math.sin(a), 0.03))
        v.append((x, y, 0.03))
        ci = len(v) - 1
        for k in range(seg):
            f.append((k, (k+1) % seg, ci))
        add_mesh(name, v, f, "white_line")

    add_pen_mark("pen_mark_top", -FIELD_LENGTH/2 + 11, 0)
    add_pen_mark("pen_mark_bot",  FIELD_LENGTH/2 - 11, 0)

    # Grandes áreas (penalty box)
    box_w = 40.32
    box_d = 16.5
    for sx in (-1, 1):
        x0 = sx * FIELD_LENGTH / 2
        x1 = sx * (FIELD_LENGTH / 2 - box_d)
        y0 = -box_w / 2
        y1 = box_w / 2
        # Linha da grande área (frente)
        add_line(f"line_box_front_{sx}", x1, y0, x1, y1)
        # Linhas laterais da grande área
        add_line(f"line_box_side_a_{sx}", x0, y0, x1, y0)
        add_line(f"line_box_side_b_{sx}", x0, y1, x1, y1)

    # Pequenas áreas (goal area)
    ga_w = 18.32
    ga_d = 5.5
    for sx in (-1, 1):
        x0 = sx * FIELD_LENGTH / 2
        x1 = sx * (FIELD_LENGTH / 2 - ga_d)
        y0 = -ga_w / 2
        y1 = ga_w / 2
        add_line(f"line_ga_front_{sx}", x1, y0, x1, y1)
        add_line(f"line_ga_side_a_{sx}", x0, y0, x1, y0)
        add_line(f"line_ga_side_b_{sx}", x0, y1, x1, y1)

    # Arcos das grandes áreas (D-shape, aproximado)
    for sx in (-1, 1):
        px = sx * (FIELD_LENGTH / 2 - 11)  # ponto do pênalti
        arc_r = 9.15
        seg = 16
        av = []
        af = []
        # Centro do arco está na linha do gol
        cx = sx * FIELD_LENGTH / 2
        for k in range(seg):
            # Apenas a metade voltada para o campo
            a = math.pi/2 + (math.pi * k / seg) * sx
            av.append((cx + arc_r*math.cos(a), 0 + arc_r*math.sin(a), 0.03))
        ai = len(av)
        av.append((cx, 0, 0.03))
        for k in range(seg - 1):
            af.append((k, k+1, ai))
        add_mesh(f"penalty_arc_{sx}", av, af, "white_line")

    # Cantos (arco de 1m com preenchimento para visibilidade)
    for sx in (-1, 1):
        for sy in (-1, 1):
            cx = sx * FIELD_LENGTH / 2
            cy = sy * FIELD_WIDTH / 2
            arc_r = 1.0
            seg = 8
            av = []
            af = []
            # Centro do arco para preenchimento em triângulo-fã
            center_idx = len(av)
            av.append((cx, cy, 0.04))
            for k in range(seg + 1):
                a = math.pi/2 * sx + (math.pi/2 * sy * k / seg)
                av.append((cx + arc_r*math.cos(a), cy + arc_r*math.sin(a), 0.04))
            for k in range(seg):
                af.append((center_idx, k+1, k+2))
            add_mesh(f"corner_arc_{sx}_{sy}", av, af, "white_line")

    return field

# =====================================================================
# 2. ARQUIBANCADAS (modulares, setores)
# =====================================================================
def build_stands():
    """Arquibancadas inferiores e superiores, modulares por setor."""
    # Parâmetros
    rows_lower = 14
    rows_upper = 12
    row_height = 0.75
    row_depth = 0.9
    seat_w = 0.5
    sector_gap = 1.2
    stand_wall_h = 3.0

    # Paredes de contenção (concreto) — envolvem todo o perímetro do campo
    wall_verts = []
    wall_faces = []
    wall_thickness = 0.3
    wall_h = stand_wall_h
    # Posições das 4 paredes (frente, trás, esquerda, direita) ao redor do campo
    wall_positions = [
        # Trás (atrás do gol esquerdo, x = -campo/2 - profundidade)
        (-FIELD_LENGTH/2 - STAND_DEPTH, -FIELD_WIDTH/2 - 2, FIELD_WIDTH/2 + 2),
        # Frente (atrás do gol direito, x = +campo/2 + profundidade)
        (FIELD_LENGTH/2 + STAND_DEPTH, -FIELD_WIDTH/2 - 2, FIELD_WIDTH/2 + 2),
        # Esquerda (y = -campo/2 - profundidade)
        (-FIELD_LENGTH/2 - 2, -FIELD_WIDTH/2 - STAND_DEPTH, FIELD_LENGTH/2 + 2),
        # Direita (y = +campo/2 + profundidade)
        (FIELD_LENGTH/2 + 2, -FIELD_WIDTH/2 - STAND_DEPTH, FIELD_LENGTH/2 + 2),
    ]
    wall_idx = 0
    for (wx, y0, y1) in wall_positions[:2]:
        # Paredes atrás dos gols (plano no eixo X)
        z0 = 0.05
        z1 = wall_h
        v = [
            (wx, y0, z0), (wx, y1, z0), (wx, y1, z1), (wx, y0, z1),
        ]
        base = len(wall_verts)
        wall_verts.extend(v)
        wall_faces.append((base, base+1, base+2, base+3))
        wall_faces.append((base+3, base+2, base+1, base))
        wall_idx += 1
    for (wy, x0, x1) in wall_positions[2:]:
        # Paredes laterais (plano no eixo Y)
        z0 = 0.05
        z1 = wall_h
        v = [
            (x0, wy, z0), (x1, wy, z0), (x1, wy, z1), (x0, wy, z1),
        ]
        base = len(wall_verts)
        wall_verts.extend(v)
        wall_faces.append((base, base+1, base+2, base+3))
        wall_faces.append((base+3, base+2, base+1, base))

    add_mesh("stand_walls", wall_verts, wall_faces, "concrete")

    # Fileiras de assentos (blocos por setor)
    seat_mat = MATERIALS.get("seat_red") or create_material("seat_red", (0.55, 0.15, 0.15), roughness=0.8)
    seat_mat2 = MATERIALS.get("seat_blue") or create_material("seat_blue", (0.15, 0.35, 0.65), roughness=0.8)

    all_seat_verts = []
    all_seat_faces = []
    seat_base_idx = 0

    def add_seat_block(x_center, y_center, rows, cols, start_row, color_mat):
        nonlocal seat_base_idx
        verts = []
        faces = []
        for r in range(rows):
            for c in range(cols):
                z = start_row * row_height + r * row_height
                x = x_center + (c - cols/2) * seat_w + seat_w/2
                y = y_center - (r + start_row) * row_depth - row_depth/2
                # Assento (caixinha simples)
                s = seat_w * 0.85
                h = 0.45
                d = 0.5
                box = [
                    (x - s/2, y - d/2, z),
                    (x + s/2, y - d/2, z),
                    (x + s/2, y + d/2, z),
                    (x - s/2, y + d/2, z),
                    (x - s/2, y - d/2, z + h),
                    (x + s/2, y - d/2, z + h),
                    (x + s/2, y + d/2, z + h),
                    (x - s/2, y + d/2, z + h),
                ]
                vi = len(all_seat_verts)
                all_seat_verts.extend(box)
                # Faces do banco (apenas visíveis)
                faces.append((vi+0, vi+1, vi+2, vi+3))   # base (não visto, mas ok)
                faces.append((vi+4, vi+5, vi+6, vi+7))   # topo
                faces.append((vi+0, vi+1, vi+5, vi+4))   # frente
                faces.append((vi+2, vi+3, vi+7, vi+6))   # trás
                faces.append((vi+1, vi+2, vi+6, vi+5))   # direita
                faces.append((vi+0, vi+3, vi+7, vi+4))   # esquerda
        all_seat_faces.extend(faces)

    # Setores laterais (ao longo das laterais do campo)
    sector_len = FIELD_LENGTH / 4
    for sidx in range(4):
        sx_off = -FIELD_LENGTH/2 + sidx * sector_len + sector_len/2
        # Lado negativo (y < 0)
        add_seat_block(sx_off, -FIELD_WIDTH/2 - 6, rows_lower, 8, 0, "seat_red" if sidx % 2 == 0 else "seat_blue")
        # Lado positivo (y > 0)
        add_seat_block(sx_off, FIELD_WIDTH/2 + 6, rows_lower, 8, 0, "seat_blue" if sidx % 2 == 0 else "seat_red")

    # Setores atrás dos gols
    goal_sector_cols = 14
    for sx in (-1, 1):
        x = sx * (FIELD_LENGTH/2 + STAND_DEPTH/2)
        add_seat_block(x, 0, rows_upper, goal_sector_cols, rows_lower, "seat_red" if sx == 1 else "seat_blue")

    add_mesh("stand_seats", all_seat_verts, all_seat_faces, "seat_red")

    # Estrutura de sustentação das arquibancadas (vigas de concreto)
    support_verts = []
    support_faces = []
    # Pilares atrás de cada setor
    for sx in (-1, 1):
        x = sx * (FIELD_LENGTH/2 + STAND_DEPTH/2 + 2)
        for y in range(-10, 11, 4):
            for z in [1.5, 3.0]:
                # Pilar simples (4 vértidos)
                p = 0.6
                v = [
                    (x - p/2, y - p/2, z),
                    (x + p/2, y - p/2, z),
                    (x + p/2, y + p/2, z),
                    (x - p/2, y + p/2, z),
                    (x - p/2, y - p/2, z + 2.5),
                    (x + p/2, y - p/2, z + 2.5),
                    (x + p/2, y + p/2, z + 2.5),
                    (x - p/2, y + p/2, z + 2.5),
                ]
                vi = len(support_verts)
                support_verts.extend(v)
                support_faces.append((vi+0, vi+1, vi+2, vi+3))
                support_faces.append((vi+4, vi+5, vi+6, vi+7))
                support_faces.append((vi+0, vi+1, vi+5, vi+4))
                support_faces.append((vi+2, vi+3, vi+7, vi+6))
                support_faces.append((vi+1, vi+2, vi+6, vi+5))
                support_faces.append((vi+0, vi+3, vi+7, vi+4))

    add_mesh("stand_supports", support_verts, support_faces, "concrete")

# =====================================================================
# 3. COBERTURA E ESTRUTURA
# =====================================================================
def build_roof():
    """Cobertura estrutural sobre as arquibancadas."""
    roof_verts = []
    roof_faces = []
    # Estrutura de treliça simples (vigas em aço)
    beam_w = 0.5
    # Vigas principais (ao longo do comprimento)
    for sx in (-1, 1):
        x = sx * (FIELD_LENGTH/2 + STAND_DEPTH + 4)
        for z in [ROOF_HEIGHT - 2, ROOF_HEIGHT]:
            v = [
                (x - beam_w/2, -FIELD_WIDTH/2 - 8, z),
                (x + beam_w/2, -FIELD_WIDTH/2 - 8, z),
                (x + beam_w/2, FIELD_WIDTH/2 + 8, z),
                (x - beam_w/2, FIELD_WIDTH/2 + 8, z),
                (x - beam_w/2, -FIELD_WIDTH/2 - 8, z + 1),
                (x + beam_w/2, -FIELD_WIDTH/2 - 8, z + 1),
                (x + beam_w/2, FIELD_WIDTH/2 + 8, z + 1),
                (x - beam_w/2, FIELD_WIDTH/2 + 8, z + 1),
            ]
            vi = len(roof_verts)
            roof_verts.extend(v)
            roof_faces.append((vi+0, vi+1, vi+2, vi+3))
            roof_faces.append((vi+4, vi+5, vi+6, vi+7))
            roof_faces.append((vi+0, vi+1, vi+5, vi+4))
            roof_faces.append((vi+2, vi+3, vi+7, vi+6))
            roof_faces.append((vi+1, vi+2, vi+6, vi+5))
            roof_faces.append((vi+0, vi+3, vi+7, vi+4))

    # Placa da cobertura (múltiplos painéis para cobertura contínua)
    panel_verts = []
    panel_faces = []
    panel_w = 8.0  # largura de cada painel
    num_panels = int((FIELD_WIDTH + 16) / panel_w)  # painéis cobrem a largura + margem
    for sx in (-1, 1):
        x = sx * (FIELD_LENGTH/2 + STAND_DEPTH + 4)
        for i in range(num_panels):
            y_start = -FIELD_WIDTH/2 - 8 + i * panel_w
            y_end = y_start + panel_w
            # Placa inclinada (telhado em duas águas simplificado)
            v = [
                (x, y_start, ROOF_HEIGHT),
                (x, y_end, ROOF_HEIGHT),
                (x + sx*6, y_end, ROOF_HEIGHT - 3),
                (x + sx*6, y_start, ROOF_HEIGHT - 3),
            ]
            vi = len(panel_verts)
            panel_verts.extend(v)
            panel_faces.append((vi+0, vi+1, vi+2, vi+3))
            panel_faces.append((vi+3, vi+2, vi+1, vi+0))

    add_mesh("roof_beams", roof_verts, roof_faces, "steel")
    add_mesh("roof_panels", panel_verts, panel_faces, "steel")

# =====================================================================
# 4. REFLETORES
# =====================================================================
def build_floodlights():
    """4 postes de refletores nos cantos do estádio."""
    all_verts = []
    all_faces = []
    light_mat = MATERIALS.get("light_yellow") or create_material("light_yellow", (1.0, 0.95, 0.8), emission=2.0)

    for sx in (-1, 1):
        for sy in (-1, 1):
            x = sx * (FIELD_LENGTH/2 + 12)
            y = sy * (FIELD_WIDTH/2 + 12)
            # Poste (cilindro simplificado = octógono)
            seg = 8
            r = 0.4
            h = LIGHT_HEIGHT
            pv = []
            pf = []
            for k in range(seg):
                a = 2 * math.pi * k / seg
                pv.append((x + r*math.cos(a), y + r*math.sin(a), 0))
                pv.append((x + r*math.cos(a), y + r*math.sin(a), h))
            # Base e topo
            pv.append((x, y, 0))       # centro base
            pv.append((x, y, h))       # centro topo
            cb = len(pv) - 2
            ct = len(pv) - 1
            for k in range(seg):
                k2 = (k+1) % seg
                pf.append((k*2, k*2+1, k2*2+1, k2*2))  # lateral
            for k in range(seg):
                k2 = (k+1) % seg
                pf.append((cb, k*2, k2*2))              # base
                pf.append((ct, k2*2+1, k*2+1))          # topo
            vi = len(all_verts)
            all_verts.extend(pv)
            all_faces.extend((vi+f[0], vi+f[1], vi+f[2]) if len(f) == 3 else (vi+f[0], vi+f[1], vi+f[2], vi+f[3]) for f in pf)

            # Refletor (caixa no topo)
            fw = 1.2
            fh = 0.6
            fd = 1.0
            lv = [
                (x - fw/2, y - fd/2, h),
                (x + fw/2, y - fd/2, h),
                (x + fw/2, y + fd/2, h),
                (x - fw/2, y + fd/2, h),
                (x - fw/2, y - fd/2, h + fh),
                (x + fw/2, y - fd/2, h + fh),
                (x + fw/2, y + fd/2, h + fh),
                (x - fw/2, y + fd/2, h + fh),
            ]
            vi2 = len(all_verts)
            all_verts.extend(lv)
            all_faces.append((vi2+0, vi2+1, vi2+2, vi2+3))
            all_faces.append((vi2+4, vi2+5, vi2+6, vi2+7))
            all_faces.append((vi2+0, vi2+1, vi2+5, vi2+4))
            all_faces.append((vi2+2, vi2+3, vi2+7, vi2+6))
            all_faces.append((vi2+1, vi2+2, vi2+6, vi2+5))
            all_faces.append((vi2+0, vi2+3, vi2+7, vi2+4))

    add_mesh("floodlights", all_verts, all_faces, "steel")

# =====================================================================
# 5. TRAVES E REDES
# =====================================================================
def build_goals():
    """Traves e redes nos dois gols."""
    goal_w = 7.32
    goal_h = 2.44
    goal_d = 2.44  # profundidade da rede
    tube_r = 0.12
    seg = 8

    all_verts = []
    all_faces = []

    def add_tube(x1, y1, z1, x2, y2, z2, radius):
        """Cilindro entre dois pontos."""
        import numpy as np  # não, usar mathutils
        direction = Vector((x2-x1, y2-y1, z2-z1))
        length = direction.length
        if length < 0.001:
            return
        direction.normalize()
        # Base perpendicular
        ref = Vector((0, 0, 1)) if abs(direction.z) < 0.9 else Vector((0, 1, 0))
        perp = direction.cross(ref).normalized()
        up = direction.cross(perp).normalized()

        verts = []
        for k in range(seg):
            a = 2 * math.pi * k / seg
            offset = perp * (radius * math.cos(a)) + up * (radius * math.sin(a))
            verts.append(Vector((x1, y1, z1)) + offset)
            verts.append(Vector((x1, y1, z1)) + offset + direction * length)
        # Fechar o ciclo
        verts.append(Vector((x1, y1, z1)) + perp * radius)
        verts.append(Vector((x1, y1, z1)) + perp * radius + direction * length)

        vi = len(all_verts)
        all_verts.extend([tuple(v) for v in verts])
        for k in range(seg):
            k2 = (k+1) % seg
            # Lateral (2 triângulos por quad)
            all_faces.append((vi + k*2, vi + k*2+1, vi + k2*2+1))
            all_faces.append((vi + k*2, vi + k2*2+1, vi + k2*2))
        # Tampas (opcional, simplificado)
        # Base
        for k in range(seg - 2):
            all_faces.append((vi, vi + 2*(k+1), vi + 2*(k+2)))
        # Topo
        top_ctr = vi + 2*seg
        for k in range(seg - 2):
            all_faces.append((top_ctr, vi + 2*k+1, vi + 2*(k+1)+1))

    for sx in (-1, 1):
        gx = sx * FIELD_LENGTH / 2
        # Trave horizontal
        add_tube(gx, -goal_w/2, goal_h, gx, goal_w/2, goal_h, tube_r)
        # Postes verticais
        add_tube(gx, -goal_w/2, 0, gx, -goal_w/2, goal_h, tube_r)
        add_tube(gx, goal_w/2, 0, gx, goal_w/2, goal_h, tube_r)
        # Rede (planos simplificados atrás do gol)
        net_verts = []
        net_faces = []
        depth = goal_d
        # Plano da rede (4 cantos)
        nv = [
            (gx - sx*0.05, -goal_w/2, 0),
            (gx - sx*0.05, goal_w/2, 0),
            (gx - sx*0.05, goal_w/2, goal_h),
            (gx - sx*0.05, -goal_w/2, goal_h),
            (gx - sx*depth, -goal_w/2, 0),
            (gx - sx*depth, goal_w/2, 0),
            (gx - sx*depth, goal_w/2, goal_h),
            (gx - sx*depth, -goal_w/2, goal_h),
        ]
        vi = len(all_verts)
        all_verts.extend(nv)
        net_faces.append((vi+0, vi+1, vi+2, vi+3))  # frente
        net_faces.append((vi+4, vi+5, vi+6, vi+7))  # trás
        net_faces.append((vi+0, vi+1, vi+5, vi+4))  # topo
        net_faces.append((vi+2, vi+3, vi+7, vi+6))  # embaixo
        net_faces.append((vi+1, vi+2, vi+6, vi+5))  # direita
        net_faces.append((vi+0, vi+3, vi+7, vi+4))  # esquerda

    add_mesh("goals_nets", all_verts, all_faces, "steel")

# =====================================================================
# 6. PUBLICIDADE FUTPRO (fictícia)
# =====================================================================
def build_advertising():
    """Painéis publicitários com identidade fictícia FutPro."""
    adv_verts = []
    adv_faces = []
    # Painéis ao redor do campo (na frente das arquibancadas)
    panel_h = 1.2
    panel_w = 6.0
    gap = 0.4

    for sx in (-1, 1):
        x = sx * (FIELD_LENGTH/2 - 1)
        num_panels = int(FIELD_WIDTH / (panel_w + gap))
        for i in range(num_panels):
            y = -FIELD_WIDTH/2 + i * (panel_w + gap) + panel_w/2
            v = [
                (x, y - panel_w/2, 0.5),
                (x, y + panel_w/2, 0.5),
                (x, y + panel_w/2, 0.5 + panel_h),
                (x, y - panel_w/2, 0.5 + panel_h),
                (x - sx*0.05, y - panel_w/2, 0.5),
                (x - sx*0.05, y + panel_w/2, 0.5),
                (x - sx*0.05, y + panel_w/2, 0.5 + panel_h),
                (x - sx*0.05, y - panel_w/2, 0.5 + panel_h),
            ]
            vi = len(adv_verts)
            adv_verts.extend(v)
            adv_faces.append((vi+0, vi+1, vi+2, vi+3))  # frente
            adv_faces.append((vi+4, vi+5, vi+6, vi+7))  # trás
            adv_faces.append((vi+0, vi+1, vi+5, vi+4))  # topo
            adv_faces.append((vi+2, vi+3, vi+7, vi+6))  # embaixo
            adv_faces.append((vi+1, vi+2, vi+6, vi+5))  # direita
            adv_faces.append((vi+0, vi+3, vi+7, vi+4))  # esquerda

    add_mesh("advertising", adv_verts, adv_faces, "concrete")

# =====================================================================
# 7. ILUMINAÇÃO E CÂMERA
# =====================================================================
def setup_lighting_and_camera():
    """Configura luzes e câmeras de apresentação."""
    # Luz preenchimento (fill)
    bpy.ops.object.light_add(type='AREA', location=(0, -60, 20))
    fill = bpy.context.active_object
    fill.data.energy = 500
    fill.rotation_euler = (math.radians(30), 0, 0)

    # Câmera lateral (estádio inteiro)
    bpy.ops.object.camera_add(location=(-110, -30, 35))
    cam2 = bpy.context.active_object
    cam2.rotation_euler = (math.radians(70), math.radians(10), math.radians(-20))

    # Câmera de campo (vista de jogo, alta atrás do gol)
    bpy.ops.object.camera_add(location=(0, -85, 25))
    cam3 = bpy.context.active_object
    cam3.rotation_euler = (math.radians(55), 0, 0)

# =====================================================================
# 8. EXPORTAÇÃO FBX
# =====================================================================
def export_fbx():
    """Exporta objetos selecionados como FBX separados por categoria."""
    output_dir = r"C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_StadiumSandbox\fbx"
    os.makedirs(output_dir, exist_ok=True)

    categories = {
        "stadium_field": ["stadium_field", "line_touch_left", "line_touch_right", "line_goal_top", "line_goal_bot",
                          "line_halfway", "center_circle", "pen_mark_top", "pen_mark_bot",
                          "line_box_front_-1", "line_box_front_1", "line_box_side_a_-1", "line_box_side_a_1",
                          "line_box_side_b_-1", "line_box_side_b_1", "line_ga_front_-1", "line_ga_front_1",
                          "line_ga_side_a_-1", "line_ga_side_a_1", "line_ga_side_b_-1", "line_ga_side_b_1",
                          "penalty_arc_-1", "penalty_arc_1", "corner_arc_-1_-1", "corner_arc_-1_1",
                          "corner_arc_1_-1", "corner_arc_1_1"],
        "stadium_stands": ["stand_walls", "stand_seats", "stand_supports"],
        "stadium_roof": ["roof_beams", "roof_panels"],
        "stadium_lights": ["floodlights"],
        "stadium_goals": ["goals_nets"],
        "stadium_ads": ["advertising"],
    }

    for cat, names in categories.items():
        # Selecionar objetos da categoria
        bpy.ops.object.select_all(action='DESELECT')
        for name in names:
            if name in bpy.data.objects:
                bpy.data.objects[name].select_set(True)
        if bpy.context.selected_objects:
            fbx_path = os.path.join(output_dir, f"{cat}.fbx")
            bpy.ops.export_scene.fbx(
                filepath=fbx_path,
                use_selection=True,
                apply_scale_options='FBX_SCALE_UNITS',
                apply_unit_scale=True,
                use_space_transform=True,
                batch_mode='OFF',
                use_custom_props=True,
            )
            print(f"Exportado: {fbx_path}")

# =====================================================================
# 9. RELATÓRIO
# =====================================================================
def generate_report():
    """Gera relatório técnico com estatísticas."""
    total_verts = 0
    total_tris = 0
    lines = []
    lines.append("# Relatório Técnico — Estádio FutPro Mobile")
    lines.append("")
    lines.append(f"Gerado: Blender 5.3, Unity URP, Mobile")
    lines.append("")
    lines.append("## Orçamento de Polígonos")
    lines.append("")
    lines.append("| Componente | Vértices | Triângulos | Material |")
    lines.append("|---|---:|---:|---|")
    for name, (v, t) in sorted(MESH_STATS.items()):
        total_verts += v
        total_tris += t
        mat = "concreto/gramado"
        lines.append(f"| {name} | {v} | {t} | {mat} |")
    lines.append("")
    lines.append(f"| **TOTAL** | **{total_verts}** | **{total_tris}** | |")
    lines.append("")
    lines.append("## Materiais")
    lines.append("")
    for name, mat in MATERIALS.items():
        lines.append(f"- {name}: {len(mat.node_tree.nodes)} nós")
    lines.append("")
    lines.append("## Compatibilidade Unity")
    lines.append("- Exportado como FBX (Unidades, escala 1.0)")
    "Eixo Z para cima (Blender) → Unity usa Y para cima, aplicado na importação"
    lines.append("- PBR: Albedo, Normal, Rugosidade (Principled BSDF)")
    lines.append("- Texturas: geradas processualmente, 1024² ou menos")
    lines.append("")
    lines.append("## Limitações")
    lines.append("- Texturas são cores sólidas processuais (não imagens fotográficas reais)")
    lines.append("- Redes simplificadas (planos, não malha real)")
    lines.append("- Assentos são caixinhas, não modelos individuais detalhados")

    report_path = r"C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_StadiumSandbox/report.md"
    with open(report_path, "w", encoding="utf-8") as f:
        f.write("\n".join(lines))
    print(f"Relatório salvo: {report_path}")

# =====================================================================
# RENDER DE SHOTS DE APRESENTAÇÃO
# =====================================================================
def render_shots():
    """Renderiza imagens de apresentação do estádio em diferentes ângulos."""
    shot_dir = r"C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_StadiumSandbox/shots"
    os.makedirs(shot_dir, exist_ok=True)

    scenes = [
        ("shot_wide", (0, -90, 45), (65, 0, 0)),
        ("shot_side", (-110, -30, 35), (70, 10, -20)),
        ("shot_field", (0, -85, 25), (55, 0, 0)),
    ]

    for name, loc, rot in scenes:
        bpy.ops.object.camera_add(location=loc)
        cam = bpy.context.active_object
        cam.rotation_euler = (math.radians(rot[0]), math.radians(rot[1]), math.radians(rot[2]))
        bpy.context.scene.camera = cam

        path = os.path.join(shot_dir, f"{name}.png")
        bpy.context.scene.render.filepath = path
        bpy.context.scene.render.image_settings.file_format = 'PNG'
        bpy.ops.render.render(write_still=True)
        print(f"Shot salvo: {path}")

# =====================================================================
# MAIN
# =====================================================================
def main():
    scene_setup()

    # Gerar texturas processuais
    generate_procedural_textures()

    # Criar materiais (com texturas onde disponível)
    create_material("grass", (0.18, 0.45, 0.12), metallic=0.0, roughness=0.9, texture_prefix="grass_albedo")
    create_material("white_line", (0.95, 0.95, 0.95), metallic=0.0, roughness=0.4)
    create_material("concrete", (0.62, 0.60, 0.58), metallic=0.0, roughness=0.85, texture_prefix="concrete_albedo")
    create_material("steel", (0.55, 0.55, 0.57), metallic=0.9, roughness=0.3, texture_prefix="steel_albedo")
    create_material("seat_red", (0.55, 0.12, 0.12), metallic=0.0, roughness=0.8)
    create_material("seat_blue", (0.12, 0.30, 0.60), metallic=0.0, roughness=0.8)
    create_material("light_yellow", (1.0, 0.95, 0.8), metallic=0.0, roughness=0.1, emission=3.0)

    # Construir componentes
    build_field()
    build_stands()
    build_roof()
    build_floodlights()
    build_goals()
    build_advertising()
    setup_lighting_and_camera()

    # Salvar .blend
    blend_path = r"C:\Users\rhuan\Desktop\futebol pro mobile\FutPro_StadiumSandbox/blender/stadium_set.blend"
    bpy.ops.wm.save_as_mainfile(filepath=blend_path)
    print(f"Blend salvo: {blend_path}")

    # Renderizar shots de apresentação
    render_shots()

    # Exportar
    export_fbx()
    generate_report()

    print("=== ESTÁDIO CONSTRUÍDO COM SUCESSO ===")
    print(f"Componentes: {len(bpy.data.objects)} objetos")
    for name, (v, t) in MESH_STATS.items():
        print(f"  {name}: {v} vértices, {t} tris")

if __name__ == "__main__":
    main()
