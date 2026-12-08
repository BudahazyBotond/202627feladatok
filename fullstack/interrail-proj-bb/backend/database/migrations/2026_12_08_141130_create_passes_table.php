<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * Run the migrations.
     */
    public function up(): void
    {
        Schema::create('passes', function (Blueprint $table) {
            $table->id();
            $table->enum("scope",["global","one_country"]);
            $table->foreignId("country_id")->nullable()->constrained("countries","id")->nullOnDelete();
            $table->enum("pass_type",["flexi","continuous"]);
            $table->integer("travel_days");
            $table->integer("validity_months")->nullable();
            $table->string("description",255)->nullable();
            $table->string("image",50)->nullable();
            $table->timestamps();
        });
    }

    /**
     * Reverse the migrations.
     */
    public function down(): void
    {
        Schema::dropIfExists('passes');
    }
};
