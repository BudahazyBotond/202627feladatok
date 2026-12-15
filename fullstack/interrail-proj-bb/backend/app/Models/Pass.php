<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Attributes\Fillable;
use Illuminate\Database\Eloquent\Attributes\Table;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;

#[Table(name:"passes")]
#[Fillable(['scope','country_id','pass_type','travel_days','validity_months','description','image'])]
class Pass extends Model
{
    /** @use HasFactory<\Database\Factories\PassFactory> */
    use HasFactory;

    function country(): BelongsTo
    {
        return $this->belongsTo(Country::class, "country_id", "id");
    }

    function prices(): HasMany
    {
        return $this->hasMany(Price::class, "pass_id", "id");
    }
}
