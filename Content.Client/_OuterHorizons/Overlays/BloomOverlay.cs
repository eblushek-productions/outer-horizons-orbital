using System;
using Content.Shared._OuterHorizons.Configuration;
using System.Numerics;
using Robust.Client.Graphics;
using Robust.Client.Player;
using Robust.Shared.Configuration;
using Robust.Shared.Enums;
using Robust.Shared.Graphics;
using Robust.Shared.Physics;
using Robust.Shared.Prototypes;
using Content.Shared.Temperature;
using Robust.Client.GameObjects;
using Robust.Client.ResourceManagement;
using Content.Client.Stylesheets.Fonts;
using Content.Shared.Temperature.Components;
using Content.Client.Atmos.EntitySystems;
using Content.Client.Atmos.Overlays;
using Robust.Shared.Utility;
using Robust.Shared.Graphics.RSI;
using Robust.Client.Utility;
using Content.Client.Overlays;
using Content.Client.Stylesheets;
using Content.Shared.Tag;
using System.Linq;
using System.Collections.Generic;
using Robust.Client.Graphics.Clyde;
using Robust.Shared.GameObjects;
using Robust.Shared.Maths;
using Content.Shared._OuterHorizons.Bloom;

namespace Content.Client._OuterHorizons.Bloom;

public sealed partial class BloomOverlay : Overlay
{
    //[Dependency] private readonly IConfigurationManager _configManager = default!;
    //[Dependency] private readonly ILightManager _lightManager = default!;
    //[Dependency] private readonly IPlayerManager _playerManager = default!;
    [Dependency] private IPrototypeManager _prototypeManager = default!;
    [Dependency] private IClyde _clyde = default!;
    //private SpriteSystem _spriteSystem;
    //private static readonly ProtoId<TagPrototype> brightTag = "Bright";
    //private static readonly ProtoId<TagPrototype> veryBrightTag = "VeryBright";
    private static readonly ProtoId<ShaderPrototype> _MainShader = "BlurSh";
    //private static readonly ProtoId<ShaderPrototype> _InvertShader = "InvertY";
    //private static readonly ProtoId<ShaderPrototype> _BrightnessShader = "BlurBrightnessAdj";
    private static readonly ProtoId<ShaderPrototype> _MainShaderBlurPassX = "BlurShPass3X";
    private static readonly ProtoId<ShaderPrototype> _MainShaderBlurPassY = "BlurShPass3Y";
    private static readonly ProtoId<ShaderPrototype> _compositeShader1 = "BlurShPass1";

    private static readonly ProtoId<ShaderPrototype> _compositePrePassShader = "BlurShPrePass";
    //[Dependency] private readonly IResourceCache _resourceCache = default!;
    private readonly ShaderInstance _shader;
    public override bool RequestScreenTexture => true;
    public override OverlaySpace Space => OverlaySpace.WorldSpace;
    //public IRenderTexture? Pass;
    //[Dependency] private ILogManager _logManager = default!;

    private IRenderTexture?[] Passes = new IRenderTexture?[] {
    null, null, null, null, null,
    null, null, null, null, null,
    null, null, null, null, null,
    null, null, null, null, null,
    null, null, null, null, null,
    null, null, null, null, null,
    null, null, null, null, null,
    null, null};
    private float[] scaleMult = new float[] {
    1080, 1070, 1060, 1050, 1040,
    1025, 1010, 990, 970, 955,
    940, 910, 900, 855, 820,
    775, 740, 700, 660, 630,
    550, 550, 500, 460, 400,
    350, 320, 290, 260, 230,
    200, 170, 140, 110, 80,
    80, 80};

    // Test profile: 10 of the original 36 post-prepass stages.
    // Keeps both separable blur pairs (20/21 and 35/36) and samples
    // representative composite stages from either side of them.
    // Restore the original chain by using indices 1 through 36.
    private static readonly int[] ActivePassIndices =
    {
        2, 5, 8, 12, 16, 20, 21, 26, 30, 34
    };
    //public System.Diagnostics.Stopwatch debSPTCH = new System.Diagnostics.Stopwatch();
    //private ISawmill _sawmill = default!;

    public BloomSpriteAddOverlay spriteAddOverlay;
    private ShaderInstance[] shaders;// = new float[] { 1f, 0.9f, 0.8f, 0.7f, 0.6f, 0.5f, 0.4f, 0.3f, 0.2f, 0.1f };
    public BloomOverlay(BloomSpriteAddOverlay spriteAddOverlay, ILogManager logManager)
    {
        IoCManager.InjectDependencies(this);
        _shader = _prototypeManager.Index(_MainShader).InstanceUnique();
        this.spriteAddOverlay = spriteAddOverlay;



        //_sawmill = logManager.GetSawmill("OH.Bloom");
        //_tags = tags;//_entityManager.System<TagSystem>();
        //_spriteSystem = spriteSystem;//_entityManager.System<SpriteSystem>();
        shaders = new ShaderInstance[]
        {
            _prototypeManager.Index(_compositePrePassShader).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),

            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),

            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),

            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),

            _prototypeManager.Index(_MainShaderBlurPassX).InstanceUnique(),
            _prototypeManager.Index(_MainShaderBlurPassY).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),

            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),

            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),
            _prototypeManager.Index(_compositeShader1).InstanceUnique(),

            _prototypeManager.Index(_MainShaderBlurPassX).InstanceUnique(),
            _prototypeManager.Index(_MainShaderBlurPassY).InstanceUnique()
        };
        ZIndex = 10000;
    }
    protected override bool BeforeDraw(in OverlayDrawArgs args)
    {
        // RequestScreenTexture is expensive; do not capture it for a viewport without an eye.
        return args.Viewport.Eye != null;
    }
    protected override void Draw(in OverlayDrawArgs args)
    {
        //debSPTCH.Start();

        if (ScreenTexture == null || args.Viewport.Eye == null)
            return;

        var worldHandle = args.WorldHandle;
        var viewport = args.WorldBounds;
        var viewportSize = args.Viewport.Size;
        worldHandle.SetTransform(Matrix3x2.Identity);

        var brightTexture = spriteAddOverlay.preDrawTextureBright;
        var veryBrightTexture = spriteAddOverlay.preDrawTextureVeryBright;
        if (brightTexture == null || veryBrightTexture == null)
            return;

        // Pass 0: combine the scene with the two extracted emissive layers.
        var baseSize = GetPassSize(viewportSize, scaleMult[0]);
        var baseTarget = Passes[0];
        if (baseTarget == null || baseTarget.Size != baseSize)
        {
            baseTarget?.Dispose();
            baseTarget = _clyde.CreateRenderTarget(
                baseSize,
                new RenderTargetFormatParameters(RenderTargetColorFormat.Rgba16F),
                new TextureSampleParameters { Filter = true });
            Passes[0] = baseTarget;
        }

        var baseBounds = new Box2(Vector2.Zero, baseSize);
        shaders[0].SetParameter("SCREEN_TEXTURE", ScreenTexture);
        shaders[0].SetParameter("BRIGHT_TEXTURE", brightTexture.Texture);
        shaders[0].SetParameter("VERY_BRIGHT_TEXTURE", veryBrightTexture.Texture);
        shaders[0].SetParameter("FOV", args.Viewport.FovRenderTarget.Texture);
        shaders[0].SetParameter("zoom",args.Viewport.Eye.Zoom);
        shaders[0].SetParameter("eyeRot",(float)args.Viewport.Eye.Rotation.Theta);


        worldHandle.RenderInRenderTarget(baseTarget, () =>
        {
            worldHandle.UseShader(shaders[0]);
            worldHandle.DrawRect(baseBounds, Color.White);
        }, Color.Transparent);

        Texture previousTexture = baseTarget.Texture;
        var originalScreenTexture = ScreenTexture;

        // Only the selected stages are rendered. Each stage samples the
        // immediately preceding rendered stage, not the preceding array slot.
        foreach (var passIndex in ActivePassIndices)
        {
            var scale = scaleMult[passIndex];
            var size = GetPassSize(viewportSize, scale);
            var target = Passes[passIndex];

            if (target == null || target.Size != size)
            {
                target?.Dispose();
                target = _clyde.CreateRenderTarget(
                    size,
                    new RenderTargetFormatParameters(RenderTargetColorFormat.Rgba16F),
                    new TextureSampleParameters { Filter = true });
                Passes[passIndex] = target;
            }

            var bounds = new Box2(Vector2.Zero, size);
            var shader = shaders[passIndex];
            shader.SetParameter("SCREEN_TEXTURE", originalScreenTexture);
            shader.SetParameter("DOWNSCALED_TEXTURE", previousTexture);
            shader.SetParameter("MULT", scale / 1080f);
            shader.SetParameter("PS", new Vector2(1f / size.X, 1f / size.Y));
            shader.SetParameter("BACK", 0);

            worldHandle.RenderInRenderTarget(target, () =>
            {
                worldHandle.UseShader(shader);
                worldHandle.DrawRect(bounds, Color.White);
            }, Color.Transparent);

            previousTexture = target.Texture;
        }

        for (int i = 35; i < 37; i++)
        {
            var scale = scaleMult[i];
            var size = GetPassSize(viewportSize, scale);
            var target = Passes[i];

            if (target == null || target.Size != size)
            {
                target?.Dispose();
                target = _clyde.CreateRenderTarget(
                    size,
                    new RenderTargetFormatParameters(RenderTargetColorFormat.Rgba16F),
                    new TextureSampleParameters { Filter = true });
                Passes[i] = target;
            }

            var bounds = new Box2(Vector2.Zero, size);
            var shader = shaders[i];
            shader.SetParameter("SCREEN_TEXTURE", originalScreenTexture);
            shader.SetParameter("DOWNSCALED_TEXTURE", previousTexture);
            shader.SetParameter("MULT", scale / 1080f);
            shader.SetParameter("PS", new Vector2(1f / size.X, 1f / size.Y));
            shader.SetParameter("BACK", 0);

            worldHandle.RenderInRenderTarget(target, () =>
            {
                worldHandle.UseShader(shader);
                worldHandle.DrawRect(bounds, Color.White);
            }, Color.Transparent);

            previousTexture = target.Texture;
        }

        _shader.SetParameter("SCREEN_TEXTURE", baseTarget.Texture);
        _shader.SetParameter("BLURRED_TEXTURE", previousTexture);
        _shader.SetParameter("PixelSize", new Vector2(1f / viewportSize.X, 1f / viewportSize.Y));
        _shader.SetParameter("UVScale", new Vector2(
            previousTexture.Size.X / (float)previousTexture.Size.Y,
            1f));

        worldHandle.UseShader(_shader);
        worldHandle.DrawRect(viewport, Color.White);
        worldHandle.UseShader(null);

        //_sawmill.Info("Bloom: " + debSPTCH.Elapsed.TotalMilliseconds);
        //debSPTCH.Stop();
        //debSPTCH.Reset();
    }

    private static Vector2i GetPassSize(Vector2i viewportSize, float scale)
    {
        var scaled = viewportSize * (scale / 1080f);
        return new Vector2i(
            Math.Max(1, (int)scaled.X),
            Math.Max(1, (int)scaled.Y));
    }
}


public sealed partial class BloomSpriteAddOverlay : Overlay
{
    //[Dependency] private readonly IConfigurationManager _configManager = default!;
    [Dependency] private IEntityManager _entityManager = default!;
    //[Dependency] private readonly SharedTransformSystem _transform = default!;
    private TagSystem? _tags;
    //[Dependency] private readonly ILightManager _lightManager = default!;
    //[Dependency] private readonly IPlayerManager _playerManager = default!;
    [Dependency] private IPrototypeManager _prototypeManager = default!;
    [Dependency] private IClyde _clyde = default!;
    private readonly List<CachedSprite> _brightSprites = new List<CachedSprite>(128);
    private readonly List<CachedSprite> _veryBrightSprites = new List<CachedSprite>(64);

    private readonly struct CachedSprite
    {
        public readonly EntityUid Uid;
        public readonly SpriteComponent Sprite;
        public readonly Matrix3x2 DrawMatrix;
        public readonly Vector2 WorldPosition;
        public readonly Angle WorldRotation;

        public CachedSprite(
            EntityUid uid,
            SpriteComponent sprite,
            Matrix3x2 drawMatrix,
            Vector2 worldPosition,
            Angle worldRotation)
        {
            Uid = uid;
            Sprite = sprite;
            DrawMatrix = drawMatrix;
            WorldPosition = worldPosition;
            WorldRotation = worldRotation;
        }
    }
    //private SpriteSystem _spriteSystem;
    private static readonly ProtoId<ShaderPrototype> _BrightnessShader = "BlurBrightnessAdj";

    [Dependency] private IResourceCache _resourceCache = default!;
    private readonly ShaderInstance _shader2;
    private readonly ShaderInstance _shader3;
    //public override bool RequestScreenTexture => true;
    public override OverlaySpace Space => OverlaySpace.WorldSpace;
    //public IRenderTexture? Pass;
    public IRenderTexture? preDrawTextureBright = null;
    public IRenderTexture? preDrawTextureVeryBright = null;

    //public System.Diagnostics.Stopwatch debSPTCH = new System.Diagnostics.Stopwatch();
    //private ISawmill _sawmill = default!;

    public BloomSpriteAddOverlay(ILogManager logManager)
    {
        IoCManager.InjectDependencies(this);
        _shader2 = _prototypeManager.Index(_BrightnessShader).InstanceUnique();
        _shader3 = _prototypeManager.Index(_BrightnessShader).InstanceUnique();

        //_sawmill = logManager.GetSawmill("OH.Bloom");

        ZIndex = 10000;
    }
    protected override bool BeforeDraw(in OverlayDrawArgs args)
    {
        if (_tags == null)
            _tags = _entityManager.System<TagSystem>();

        return true;
    }
    protected override void Draw(in OverlayDrawArgs args)
    {
        //debSPTCH.Start();

        var eye = args.Viewport.Eye;
        if (eye == null || _tags == null)
            return;

        var brightTarget = preDrawTextureBright;
        if (brightTarget == null || brightTarget.Size != args.Viewport.Size)
        {
            brightTarget?.Dispose();
            brightTarget = _clyde.CreateRenderTarget(
                args.Viewport.Size,
                new RenderTargetFormatParameters(RenderTargetColorFormat.Rgba16F),
                new TextureSampleParameters { Filter = true });
            preDrawTextureBright = brightTarget;
        }

        var veryBrightTarget = preDrawTextureVeryBright;
        if (veryBrightTarget == null || veryBrightTarget.Size != args.Viewport.Size)
        {
            veryBrightTarget?.Dispose();
            veryBrightTarget = _clyde.CreateRenderTarget(
                args.Viewport.Size,
                new RenderTargetFormatParameters(RenderTargetColorFormat.Rgba16F),
                new TextureSampleParameters { Filter = true });
            preDrawTextureVeryBright = veryBrightTarget;
        }

        var worldHandle = args.WorldHandle;
        var viewport = args.WorldBounds;
        var cullBounds = viewport.Enlarged(1.1f);
        var eyeRotation = eye.Rotation;
        var vprt = args.Viewport;
        var invMatrix = args.Viewport.GetWorldToLocalMatrix();
        var tags = _tags;

        // One ECS traversal per frame. World transforms and viewport culling are
        // calculated once, then the matching sprites are routed to reusable lists.
        _brightSprites.Clear();
        _veryBrightSprites.Clear();

        var query = _entityManager.EntityQueryEnumerator<BloomComponent>(); // , TagComponent, TransformComponent
        while (query.MoveNext(out var uid, out var bloom)) //, out var tag, out var xform
        {
            if (!_entityManager.TryGetComponent(uid, out SpriteComponent? sprite) || !_entityManager.TryGetComponent(uid, out TransformComponent? xform) || !sprite.Visible)
                continue;

            var (worldPos, worldRot, worldMatrix) = xform.GetWorldPositionRotationMatrix();
            if (!cullBounds.Contains(worldPos))
                continue;

            var drawMatrix = xform.GridUid != null
                ? worldMatrix * invMatrix
                : invMatrix;

            var cached = new CachedSprite(uid, sprite, drawMatrix, worldPos, worldRot);
            if (!bloom.VB)
                _brightSprites.Add(cached);
            else _veryBrightSprites.Add(cached);
        }

        _shader2.SetParameter("Bright", 1f);
        worldHandle.RenderInRenderTarget(brightTarget, () =>
        {
            //worldHandle.UseShader(null);
            //worldHandle.SetTransform(invMatrix);
            worldHandle.UseShader(_shader2);
            foreach (var item in _brightSprites)
            {
                worldHandle.SetTransform(item.DrawMatrix);
                RenderSprite(
                    (item.Uid, item.Sprite),
                    item.DrawMatrix,
                    worldHandle,
                    eyeRotation,
                    item.WorldRotation,
                    item.WorldPosition);
                //worldHandle.UseShader(null);
            }
            worldHandle.UseShader(null);
            //worldHandle.SetTransform(invMatrix);
            //worldHandle.DrawTextureRect(vprt.FovRenderTarget.Texture, viewport);
        }, Color.Transparent);

        _shader3.SetParameter("Bright", 2f);
        worldHandle.RenderInRenderTarget(veryBrightTarget, () =>
        {
            //worldHandle.UseShader(null);
            //worldHandle.SetTransform(invMatrix);
            worldHandle.UseShader(_shader3);
            foreach (var item in _veryBrightSprites)
            {
                worldHandle.SetTransform(item.DrawMatrix);
                RenderSprite(
                    (item.Uid, item.Sprite),
                    item.DrawMatrix,
                    worldHandle,
                    eyeRotation,
                    item.WorldRotation,
                    item.WorldPosition);
                //worldHandle.UseShader(null);
            }
            worldHandle.UseShader(null);
            //worldHandle.SetTransform(invMatrix);
            //worldHandle.DrawTextureRect(vprt.FovRenderTarget.Texture, viewport);
        }, Color.Transparent);
        worldHandle.SetTransform(Matrix3x2.Identity);
        worldHandle.UseShader(null);
        //_sawmill.Info("ReDraw sprites: " + debSPTCH.Elapsed.TotalMilliseconds);
        //debSPTCH.Stop();
        //debSPTCH.Reset();
    }

    // похуй блять, я скопировал код рендера спрайтов из робаста. я не собираюсь ебаться с этой хернёй и пытаться повторить их систему рендера спрайтов, мне похуй, я лучше возьму реальный способ.

    public void RenderSprite(
        Entity<SpriteComponent> sprite,
        Matrix3x2 invMatrix,
        in DrawingHandleWorld drawingHandle,
        Angle eyeRotation,
        Angle worldRotation,
        Vector2 worldPosition)
    {
        RenderSprite(sprite,
            invMatrix,
            drawingHandle,
            eyeRotation,
            worldRotation,
            worldPosition,
            sprite.Comp.EnableDirectionOverride ? sprite.Comp.DirectionOverride : null
            );
    }

    public void RenderSprite(
        Entity<SpriteComponent> sprite,
        Matrix3x2 invMatrix,
        in DrawingHandleWorld drawingHandle,
        Angle eyeRotation,
        Angle worldRotation,
        Vector2 worldPosition,
        Direction? overrideDirection)
    {

        // TODO SPRITE RENDERING
        // Add fast path for simple sprites.
        // I.e., when a sprite is modified, check if it is "simple". If it is. cache texture information in a struct
        // and use a fast path here.
        // E.g., simple 1-directional, 1-layer sprites can basically become a direct texture draw call. (most in game items).
        // Similarly, 1-directional multi-layer sprites can become a sequence of direct draw calls (most in game walls).

        var angle = worldRotation + eyeRotation; // angle on-screen. Used to decide the direction of 4/8 directional RSIs
        angle = angle.Reduced().FlipPositive();  // Reduce the angles to fix math shenanigans

        var cardinal = Angle.Zero;

        // If we have a 1-directional sprite then snap it to try and always face it south if applicable.
        if (sprite.Comp is { NoRotation: false, SnapCardinals: true })
            cardinal = angle.RoundToCardinalAngle();

        // worldRotation + eyeRotation should be the angle of the entity on-screen. If no-rot is enabled this is just set to zero.
        // However, at some point later the eye-matrix is applied separately, so we subtract -eye rotation for now:
        var entityMatrix = Matrix3Helpers.CreateTransform(new Vector2(0, 0), sprite.Comp.NoRotation ? -eyeRotation - worldRotation : -cardinal) * invMatrix;//Matrix3Helpers.CreateTransform(worldPosition, sprite.Comp.NoRotation ? -eyeRotation : worldRotation - cardinal);
        var spriteMatrix = Matrix3x2.Multiply(sprite.Comp.LocalMatrix, entityMatrix);

        // Fast path for when all sprites use the same transform matrix
        if (!sprite.Comp.GranularLayersRendering)
        {
            foreach (var layer in sprite.Comp.LayerData)
            {
                RenderLayer(sprite, invMatrix, layer, drawingHandle, ref spriteMatrix, angle, overrideDirection);
            }
            return;
        }

        //Default rendering (NoRotation = false)
        entityMatrix = invMatrix;//Matrix3Helpers.CreateTransform(worldPosition, worldRotation);
        var transformDefault = Matrix3x2.Multiply(sprite.Comp.LocalMatrix, entityMatrix);

        //Snap to cardinals
        entityMatrix = Matrix3Helpers.CreateTransform(new Vector2(0, 0), -angle.RoundToCardinalAngle()) * invMatrix;//Matrix3Helpers.CreateTransform(worldPosition, worldRotation - );
        var transformSnap = Matrix3x2.Multiply(sprite.Comp.LocalMatrix, entityMatrix);

        //No rotation
        entityMatrix = Matrix3Helpers.CreateTransform(new Vector2(0, 0), -eyeRotation - worldRotation) * invMatrix;//Matrix3Helpers.CreateTransform(worldPosition, -eyeRotation);
        var transformNoRot = Matrix3x2.Multiply(sprite.Comp.LocalMatrix, entityMatrix);

        foreach (var layer in sprite.Comp.LayerData)
        {
            switch (layer.RenderingStrategy)
            {
                case LayerRenderingStrategy.UseSpriteStrategy:
                    RenderLayer(sprite, invMatrix, layer, drawingHandle, ref spriteMatrix, angle, overrideDirection);
                    break;
                case LayerRenderingStrategy.Default:
                    RenderLayer(sprite, invMatrix, layer, drawingHandle, ref transformDefault, angle, overrideDirection);
                    break;
                case LayerRenderingStrategy.NoRotation:
                    RenderLayer(sprite, invMatrix, layer, drawingHandle, ref transformNoRot, angle, overrideDirection);
                    break;
                case LayerRenderingStrategy.SnapToCardinals:
                    RenderLayer(sprite, invMatrix, layer, drawingHandle, ref transformSnap, angle, overrideDirection);
                    break;
                default:
                    //Log.Error($"Tried to render a layer with unknown rendering stragegy: {layer.RenderingStrategy}");
                    break;
            }
        }
    }

    /// <summary>
    /// Render a layer. This assumes that the input angle is between 0 and 2pi.
    /// </summary>
    private void RenderLayer(Entity<SpriteComponent> sprite, Matrix3x2 invMatrix, Robust.Client.GameObjects.SpriteComponent.Layer layer, in DrawingHandleWorld drawingHandle, ref Matrix3x2 spriteMatrix, Angle angle, Direction? overrideDirection)
    {
        if (!layer.Visible || layer.Blank || layer.ShaderPrototype == null || layer.ShaderPrototype.Value.Id != "unshaded")
            return;

        var state = layer.ActualState;
        var dir = state == null ? RsiDirection.South : Robust.Client.GameObjects.SpriteComponent.Layer.GetDirection(state.RsiDirections, angle);

        // Set the drawing transform for this layer
        layer.GetLayerDrawMatrix(dir, out var layerMatrix);

        // The direction used to draw the sprite can differ from the one that the angle would naively suggest,
        // due to direction overrides or offsets.
        if (overrideDirection != null && state != null)
            dir = overrideDirection.Value.Convert(state.RsiDirections);
        dir = dir.OffsetRsiDir(layer.DirOffset);

        Texture? atlasTexture = null;
        Texture texture;
        if (state != null)
        {
            atlasTexture = state.GetFrame(dir, layer.AnimationFrame);
            texture = atlasTexture;
        }
        else
        {
            texture = layer.Texture ?? GetFallbackTexture();
        }

        // TODO SPRITE
        // Refactor shader-param-layers to a separate layer type after layers are split into types & collections.
        // I.e., separate Layer -> RsiLayer, TextureLayer, LayerCollection, SpriteLayer, and ShaderLayer
        //if (layer.CopyToShaderParameters != null)
        //{
        //HandleShaderLayer(layer, texture, layer.CopyToShaderParameters);
        //    return;
        //}

        // Set the drawing transform for this layer
        var transformMatrix = Matrix3x2.Multiply(layerMatrix, spriteMatrix);
        //var transformMatrix2 = Matrix3x2.Multiply(invMatrix, transformMatrix);
        //Matrix3x2.Invert(invMatrix, out var m);

        //drawingHandle.SetTransform(in transformMatrix);
        //drawingHandle.SetTransform(in invMatrix);
        drawingHandle.SetTransform(in transformMatrix);
        //drawingHandle.SetTransform(in invMatrix);

        //drawingHandle.UseShader(_shader2);
        //if (layer.Shader != null)
        //    drawingHandle.UseShader(layer.Shader);

        var layerColor = sprite.Comp.Color * layer.Color;
        var textureSize = texture.Size / (float)EyeManager.PixelsPerMeter;
        var quad = Box2.FromDimensions(textureSize / -2, textureSize);


        DebugTools.AssertNull(layer.Shader);
        DebugTools.Assert(layerColor is { R: >= 0, G: >= 0, B: >= 0, A: >= 0 }, "Default shader should not be used with negative color modulation.");

        // Negative color modulation values are by the default shader to disable light shading.
        // Specifically we set colour = - 1 - colour
        // This is good enough to ensure that non-negative values become negative & is trivially invertible.
        layerColor = new(new Vector4(-1) - layerColor.RGBA);


        if (atlasTexture != null)
            drawingHandle.DrawTextureRect(atlasTexture, quad, layerColor);
        else
            drawingHandle.DrawTextureRectRegion(texture, quad, layerColor);

        if (layer.Shader != null)
            drawingHandle.UseShader(null);
    }

    public Texture GetFallbackTexture()
    {
        return _resourceCache.GetFallback<TextureResource>().Texture;
    }

}
